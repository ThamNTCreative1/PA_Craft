var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i1890 = root || request.c( 'UnityEngine.JointSpring' )
  var i1891 = data
  i1890.spring = i1891[0]
  i1890.damper = i1891[1]
  i1890.targetPosition = i1891[2]
  return i1890
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i1892 = root || request.c( 'UnityEngine.JointMotor' )
  var i1893 = data
  i1892.m_TargetVelocity = i1893[0]
  i1892.m_Force = i1893[1]
  i1892.m_FreeSpin = i1893[2]
  return i1892
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i1894 = root || request.c( 'UnityEngine.JointLimits' )
  var i1895 = data
  i1894.m_Min = i1895[0]
  i1894.m_Max = i1895[1]
  i1894.m_Bounciness = i1895[2]
  i1894.m_BounceMinVelocity = i1895[3]
  i1894.m_ContactDistance = i1895[4]
  i1894.minBounce = i1895[5]
  i1894.maxBounce = i1895[6]
  return i1894
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i1896 = root || request.c( 'UnityEngine.JointDrive' )
  var i1897 = data
  i1896.m_PositionSpring = i1897[0]
  i1896.m_PositionDamper = i1897[1]
  i1896.m_MaximumForce = i1897[2]
  i1896.m_UseAcceleration = i1897[3]
  return i1896
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i1898 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i1899 = data
  i1898.m_Spring = i1899[0]
  i1898.m_Damper = i1899[1]
  return i1898
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i1900 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i1901 = data
  i1900.m_Limit = i1901[0]
  i1900.m_Bounciness = i1901[1]
  i1900.m_ContactDistance = i1901[2]
  return i1900
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i1902 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i1903 = data
  i1902.m_ExtremumSlip = i1903[0]
  i1902.m_ExtremumValue = i1903[1]
  i1902.m_AsymptoteSlip = i1903[2]
  i1902.m_AsymptoteValue = i1903[3]
  i1902.m_Stiffness = i1903[4]
  return i1902
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i1904 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i1905 = data
  i1904.m_LowerAngle = i1905[0]
  i1904.m_UpperAngle = i1905[1]
  return i1904
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i1906 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i1907 = data
  i1906.m_MotorSpeed = i1907[0]
  i1906.m_MaximumMotorTorque = i1907[1]
  return i1906
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i1908 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i1909 = data
  i1908.m_DampingRatio = i1909[0]
  i1908.m_Frequency = i1909[1]
  i1908.m_Angle = i1909[2]
  return i1908
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i1910 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i1911 = data
  i1910.m_LowerTranslation = i1911[0]
  i1910.m_UpperTranslation = i1911[1]
  return i1910
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i1912 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i1913 = data
  i1912.position = new pc.Vec3( i1913[0], i1913[1], i1913[2] )
  i1912.scale = new pc.Vec3( i1913[3], i1913[4], i1913[5] )
  i1912.rotation = new pc.Quat(i1913[6], i1913[7], i1913[8], i1913[9])
  return i1912
}

Deserializers["CherryGame.BlockCharacter"] = function (request, data, root) {
  var i1914 = root || request.c( 'CherryGame.BlockCharacter' )
  var i1915 = data
  request.r(i1915[0], i1915[1], 0, i1914, 'head')
  request.r(i1915[2], i1915[3], 0, i1914, 'body')
  request.r(i1915[4], i1915[5], 0, i1914, 'rightArm')
  request.r(i1915[6], i1915[7], 0, i1914, 'leftArm')
  request.r(i1915[8], i1915[9], 0, i1914, 'rightLeg')
  request.r(i1915[10], i1915[11], 0, i1914, 'leftLeg')
  request.r(i1915[12], i1915[13], 0, i1914, 'handSocket')
  i1914.walkSwing = i1915[14]
  i1914.walkCycleSpeed = i1915[15]
  i1914.idleSway = i1915[16]
  i1914.holdArmPitch = i1915[17]
  i1914.equipDuration = i1915[18]
  i1914.swingDuration = i1915[19]
  return i1914
}

Deserializers["CherryGame.ThirdPersonController"] = function (request, data, root) {
  var i1916 = root || request.c( 'CherryGame.ThirdPersonController' )
  var i1917 = data
  request.r(i1917[0], i1917[1], 0, i1916, 'cameraTransform')
  request.r(i1917[2], i1917[3], 0, i1916, 'joystick')
  request.r(i1917[4], i1917[5], 0, i1916, 'character')
  request.r(i1917[6], i1917[7], 0, i1916, 'world')
  i1916.moveSpeed = i1917[8]
  i1916.turnSpeed = i1917[9]
  i1916.gravity = i1917[10]
  i1916.radius = i1917[11]
  i1916.bodyHeight = i1917[12]
  i1916.stepHeight = i1917[13]
  i1916.stepUpSpeed = i1917[14]
  i1916.fallRespawnY = i1917[15]
  return i1916
}

Deserializers["CherryGame.BlockPlacer"] = function (request, data, root) {
  var i1918 = root || request.c( 'CherryGame.BlockPlacer' )
  var i1919 = data
  request.r(i1919[0], i1919[1], 0, i1918, 'cam')
  request.r(i1919[2], i1919[3], 0, i1918, 'world')
  request.r(i1919[4], i1919[5], 0, i1918, 'hotbar')
  request.r(i1919[6], i1919[7], 0, i1918, 'character')
  request.r(i1919[8], i1919[9], 0, i1918, 'player')
  request.r(i1919[10], i1919[11], 0, i1918, 'outline')
  request.r(i1919[12], i1919[13], 0, i1918, 'placedRoot')
  i1918.reach = i1919[14]
  i1918.maxBlocks = i1919[15]
  i1918.playerRadius = i1919[16]
  i1918.playerHeight = i1919[17]
  i1918.aimViewport = new pc.Vec2( i1919[18], i1919[19] )
  i1918.OnPlaced = request.d('System.Action', i1919[20], i1918.OnPlaced)
  return i1918
}

Deserializers["System.Action"] = function (request, data, root) {
  var i1920 = root || request.c( 'System.Action' )
  var i1921 = data
  return i1920
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1922 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1923 = data
  request.r(i1923[0], i1923[1], 0, i1922, 'sharedMesh')
  return i1922
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1924 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1925 = data
  request.r(i1925[0], i1925[1], 0, i1924, 'additionalVertexStreams')
  i1924.enabled = !!i1925[2]
  request.r(i1925[3], i1925[4], 0, i1924, 'sharedMaterial')
  var i1927 = i1925[5]
  var i1926 = []
  for(var i = 0; i < i1927.length; i += 2) {
  request.r(i1927[i + 0], i1927[i + 1], 2, i1926, '')
  }
  i1924.sharedMaterials = i1926
  i1924.receiveShadows = !!i1925[6]
  i1924.shadowCastingMode = i1925[7]
  i1924.sortingLayerID = i1925[8]
  i1924.sortingOrder = i1925[9]
  i1924.lightmapIndex = i1925[10]
  i1924.lightmapSceneIndex = i1925[11]
  i1924.lightmapScaleOffset = new pc.Vec4( i1925[12], i1925[13], i1925[14], i1925[15] )
  i1924.lightProbeUsage = i1925[16]
  i1924.reflectionProbeUsage = i1925[17]
  return i1924
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i1930 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i1931 = data
  i1930.name = i1931[0]
  i1930.tagId = i1931[1]
  i1930.enabled = !!i1931[2]
  i1930.isStatic = !!i1931[3]
  i1930.layer = i1931[4]
  return i1930
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i1932 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i1933 = data
  i1932.name = i1933[0]
  i1932.halfPrecision = !!i1933[1]
  i1932.useSimplification = !!i1933[2]
  i1932.useUInt32IndexFormat = !!i1933[3]
  i1932.vertexCount = i1933[4]
  i1932.aabb = i1933[5]
  var i1935 = i1933[6]
  var i1934 = []
  for(var i = 0; i < i1935.length; i += 1) {
    i1934.push( !!i1935[i + 0] );
  }
  i1932.streams = i1934
  i1932.vertices = i1933[7]
  var i1937 = i1933[8]
  var i1936 = []
  for(var i = 0; i < i1937.length; i += 1) {
    i1936.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i1937[i + 0]) );
  }
  i1932.subMeshes = i1936
  var i1939 = i1933[9]
  var i1938 = []
  for(var i = 0; i < i1939.length; i += 16) {
    i1938.push( new pc.Mat4().setData(i1939[i + 0], i1939[i + 1], i1939[i + 2], i1939[i + 3],  i1939[i + 4], i1939[i + 5], i1939[i + 6], i1939[i + 7],  i1939[i + 8], i1939[i + 9], i1939[i + 10], i1939[i + 11],  i1939[i + 12], i1939[i + 13], i1939[i + 14], i1939[i + 15]) );
  }
  i1932.bindposes = i1938
  var i1941 = i1933[10]
  var i1940 = []
  for(var i = 0; i < i1941.length; i += 1) {
    i1940.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i1941[i + 0]) );
  }
  i1932.blendShapes = i1940
  return i1932
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i1946 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i1947 = data
  i1946.triangles = i1947[0]
  return i1946
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i1952 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i1953 = data
  i1952.name = i1953[0]
  var i1955 = i1953[1]
  var i1954 = []
  for(var i = 0; i < i1955.length; i += 1) {
    i1954.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i1955[i + 0]) );
  }
  i1952.frames = i1954
  return i1952
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i1956 = root || new pc.UnityMaterial()
  var i1957 = data
  i1956.name = i1957[0]
  request.r(i1957[1], i1957[2], 0, i1956, 'shader')
  i1956.renderQueue = i1957[3]
  i1956.enableInstancing = !!i1957[4]
  var i1959 = i1957[5]
  var i1958 = []
  for(var i = 0; i < i1959.length; i += 1) {
    i1958.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i1959[i + 0]) );
  }
  i1956.floatParameters = i1958
  var i1961 = i1957[6]
  var i1960 = []
  for(var i = 0; i < i1961.length; i += 1) {
    i1960.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i1961[i + 0]) );
  }
  i1956.colorParameters = i1960
  var i1963 = i1957[7]
  var i1962 = []
  for(var i = 0; i < i1963.length; i += 1) {
    i1962.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i1963[i + 0]) );
  }
  i1956.vectorParameters = i1962
  var i1965 = i1957[8]
  var i1964 = []
  for(var i = 0; i < i1965.length; i += 1) {
    i1964.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i1965[i + 0]) );
  }
  i1956.textureParameters = i1964
  var i1967 = i1957[9]
  var i1966 = []
  for(var i = 0; i < i1967.length; i += 1) {
    i1966.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i1967[i + 0]) );
  }
  i1956.materialFlags = i1966
  return i1956
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i1970 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i1971 = data
  i1970.name = i1971[0]
  i1970.value = i1971[1]
  return i1970
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i1974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i1975 = data
  i1974.name = i1975[0]
  i1974.value = new pc.Color(i1975[1], i1975[2], i1975[3], i1975[4])
  return i1974
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i1978 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i1979 = data
  i1978.name = i1979[0]
  i1978.value = new pc.Vec4( i1979[1], i1979[2], i1979[3], i1979[4] )
  return i1978
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i1982 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i1983 = data
  i1982.name = i1983[0]
  request.r(i1983[1], i1983[2], 0, i1982, 'value')
  return i1982
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i1986 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i1987 = data
  i1986.name = i1987[0]
  i1986.enabled = !!i1987[1]
  return i1986
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i1988 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i1989 = data
  i1988.name = i1989[0]
  i1988.width = i1989[1]
  i1988.height = i1989[2]
  i1988.mipmapCount = i1989[3]
  i1988.anisoLevel = i1989[4]
  i1988.filterMode = i1989[5]
  i1988.hdr = !!i1989[6]
  i1988.format = i1989[7]
  i1988.wrapMode = i1989[8]
  i1988.alphaIsTransparency = !!i1989[9]
  i1988.alphaSource = i1989[10]
  i1988.graphicsFormat = i1989[11]
  i1988.sRGBTexture = !!i1989[12]
  i1988.desiredColorSpace = i1989[13]
  i1988.wrapU = i1989[14]
  i1988.wrapV = i1989[15]
  return i1988
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Cubemap"] = function (request, data, root) {
  var i1990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Cubemap' )
  var i1991 = data
  i1990.name = i1991[0]
  i1990.atlasId = i1991[1]
  i1990.mipmapCount = i1991[2]
  i1990.hdr = !!i1991[3]
  i1990.size = i1991[4]
  i1990.anisoLevel = i1991[5]
  i1990.filterMode = i1991[6]
  var i1993 = i1991[7]
  var i1992 = []
  for(var i = 0; i < i1993.length; i += 4) {
    i1992.push( UnityEngine.Rect.MinMaxRect(i1993[i + 0], i1993[i + 1], i1993[i + 2], i1993[i + 3]) );
  }
  i1990.rects = i1992
  i1990.wrapU = i1991[8]
  i1990.wrapV = i1991[9]
  return i1990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1996 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1997 = data
  i1996.name = i1997[0]
  i1996.index = i1997[1]
  i1996.startup = !!i1997[2]
  return i1996
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1998 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1999 = data
  i1998.aspect = i1999[0]
  i1998.orthographic = !!i1999[1]
  i1998.orthographicSize = i1999[2]
  i1998.backgroundColor = new pc.Color(i1999[3], i1999[4], i1999[5], i1999[6])
  i1998.nearClipPlane = i1999[7]
  i1998.farClipPlane = i1999[8]
  i1998.fieldOfView = i1999[9]
  i1998.depth = i1999[10]
  i1998.clearFlags = i1999[11]
  i1998.cullingMask = i1999[12]
  i1998.rect = i1999[13]
  request.r(i1999[14], i1999[15], 0, i1998, 'targetTexture')
  i1998.usePhysicalProperties = !!i1999[16]
  i1998.focalLength = i1999[17]
  i1998.sensorSize = new pc.Vec2( i1999[18], i1999[19] )
  i1998.lensShift = new pc.Vec2( i1999[20], i1999[21] )
  i1998.gateFit = i1999[22]
  i1998.commandBufferCount = i1999[23]
  i1998.cameraType = i1999[24]
  i1998.enabled = !!i1999[25]
  return i1998
}

Deserializers["CherryGame.ThirdPersonCamera"] = function (request, data, root) {
  var i2000 = root || request.c( 'CherryGame.ThirdPersonCamera' )
  var i2001 = data
  request.r(i2001[0], i2001[1], 0, i2000, 'target')
  request.r(i2001[2], i2001[3], 0, i2000, 'world')
  i2000.pivotOffset = new pc.Vec3( i2001[4], i2001[5], i2001[6] )
  i2000.shoulderOffset = i2001[7]
  i2000.distance = i2001[8]
  i2000.portraitDistanceMul = i2001[9]
  i2000.landscapeFov = i2001[10]
  i2000.portraitFov = i2001[11]
  i2000.portraitShoulderMul = i2001[12]
  i2000.minDistance = i2001[13]
  i2000.pitch = i2001[14]
  i2000.minPitch = i2001[15]
  i2000.maxPitch = i2001[16]
  i2000.dragSensitivity = i2001[17]
  i2000.autoFollow = i2001[18]
  i2000.autoFollowDelay = i2001[19]
  i2000.groundClearance = i2001[20]
  i2000.collisionSteps = i2001[21]
  i2000.inputEnabled = !!i2001[22]
  return i2000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i2002 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i2003 = data
  i2002.type = i2003[0]
  i2002.color = new pc.Color(i2003[1], i2003[2], i2003[3], i2003[4])
  i2002.cullingMask = i2003[5]
  i2002.intensity = i2003[6]
  i2002.range = i2003[7]
  i2002.spotAngle = i2003[8]
  i2002.shadows = i2003[9]
  i2002.shadowNormalBias = i2003[10]
  i2002.shadowBias = i2003[11]
  i2002.shadowStrength = i2003[12]
  i2002.shadowResolution = i2003[13]
  i2002.lightmapBakeType = i2003[14]
  i2002.renderMode = i2003[15]
  request.r(i2003[16], i2003[17], 0, i2002, 'cookie')
  i2002.cookieSize = i2003[18]
  i2002.shadowNearPlane = i2003[19]
  i2002.occlusionMaskChannel = i2003[20]
  i2002.isBaked = !!i2003[21]
  i2002.mixedLightingMode = i2003[22]
  i2002.enabled = !!i2003[23]
  return i2002
}

Deserializers["CherryGame.VoxelWorld"] = function (request, data, root) {
  var i2004 = root || request.c( 'CherryGame.VoxelWorld' )
  var i2005 = data
  i2004.originX = i2005[0]
  i2004.originZ = i2005[1]
  i2004.sizeX = i2005[2]
  i2004.sizeZ = i2005[3]
  i2004.heights = i2005[4]
  var i2007 = i2005[5]
  var i2006 = []
  for(var i = 0; i < i2007.length; i += 1) {
    i2006.push( i2007[i + 0] );
  }
  i2004.blocked = i2006
  i2004.staticSolids = i2005[6]
  return i2004
}

Deserializers["UnityEngine.EventSystems.EventSystem"] = function (request, data, root) {
  var i2010 = root || request.c( 'UnityEngine.EventSystems.EventSystem' )
  var i2011 = data
  request.r(i2011[0], i2011[1], 0, i2010, 'm_FirstSelected')
  i2010.m_sendNavigationEvents = !!i2011[2]
  i2010.m_DragThreshold = i2011[3]
  return i2010
}

Deserializers["UnityEngine.EventSystems.StandaloneInputModule"] = function (request, data, root) {
  var i2012 = root || request.c( 'UnityEngine.EventSystems.StandaloneInputModule' )
  var i2013 = data
  i2012.m_HorizontalAxis = i2013[0]
  i2012.m_VerticalAxis = i2013[1]
  i2012.m_SubmitButton = i2013[2]
  i2012.m_CancelButton = i2013[3]
  i2012.m_InputActionsPerSecond = i2013[4]
  i2012.m_RepeatDelay = i2013[5]
  i2012.m_ForceModuleActive = !!i2013[6]
  i2012.m_SendPointerHoverToParent = !!i2013[7]
  return i2012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2015 = data
  i2014.pivot = new pc.Vec2( i2015[0], i2015[1] )
  i2014.anchorMin = new pc.Vec2( i2015[2], i2015[3] )
  i2014.anchorMax = new pc.Vec2( i2015[4], i2015[5] )
  i2014.sizeDelta = new pc.Vec2( i2015[6], i2015[7] )
  i2014.anchoredPosition3D = new pc.Vec3( i2015[8], i2015[9], i2015[10] )
  i2014.rotation = new pc.Quat(i2015[11], i2015[12], i2015[13], i2015[14])
  i2014.scale = new pc.Vec3( i2015[15], i2015[16], i2015[17] )
  return i2014
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i2016 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i2017 = data
  i2016.planeDistance = i2017[0]
  i2016.referencePixelsPerUnit = i2017[1]
  i2016.isFallbackOverlay = !!i2017[2]
  i2016.renderMode = i2017[3]
  i2016.renderOrder = i2017[4]
  i2016.sortingLayerName = i2017[5]
  i2016.sortingOrder = i2017[6]
  i2016.scaleFactor = i2017[7]
  request.r(i2017[8], i2017[9], 0, i2016, 'worldCamera')
  i2016.overrideSorting = !!i2017[10]
  i2016.pixelPerfect = !!i2017[11]
  i2016.targetDisplay = i2017[12]
  i2016.overridePixelPerfect = !!i2017[13]
  i2016.enabled = !!i2017[14]
  return i2016
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i2018 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i2019 = data
  i2018.m_UiScaleMode = i2019[0]
  i2018.m_ReferencePixelsPerUnit = i2019[1]
  i2018.m_ScaleFactor = i2019[2]
  i2018.m_ReferenceResolution = new pc.Vec2( i2019[3], i2019[4] )
  i2018.m_ScreenMatchMode = i2019[5]
  i2018.m_MatchWidthOrHeight = i2019[6]
  i2018.m_PhysicalUnit = i2019[7]
  i2018.m_FallbackScreenDPI = i2019[8]
  i2018.m_DefaultSpriteDPI = i2019[9]
  i2018.m_DynamicPixelsPerUnit = i2019[10]
  i2018.m_PresetInfoIsWorld = !!i2019[11]
  return i2018
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i2020 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i2021 = data
  i2020.m_IgnoreReversedGraphics = !!i2021[0]
  i2020.m_BlockingObjects = i2021[1]
  i2020.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i2021[2] )
  return i2020
}

Deserializers["CherryGame.ResponsiveUI"] = function (request, data, root) {
  var i2022 = root || request.c( 'CherryGame.ResponsiveUI' )
  var i2023 = data
  request.r(i2023[0], i2023[1], 0, i2022, 'scaler')
  i2022.landscapeReference = new pc.Vec2( i2023[2], i2023[3] )
  i2022.portraitReference = new pc.Vec2( i2023[4], i2023[5] )
  var i2025 = i2023[6]
  var i2024 = []
  for(var i = 0; i < i2025.length; i += 1) {
    i2024.push( request.d('CherryGame.ResponsiveUI+RectEntry', i2025[i + 0]) );
  }
  i2022.rects = i2024
  var i2027 = i2023[7]
  var i2026 = []
  for(var i = 0; i < i2027.length; i += 1) {
    i2026.push( request.d('CherryGame.ResponsiveUI+TextEntry', i2027[i + 0]) );
  }
  i2022.texts = i2026
  return i2022
}

Deserializers["CherryGame.ResponsiveUI+RectEntry"] = function (request, data, root) {
  var i2030 = root || request.c( 'CherryGame.ResponsiveUI+RectEntry' )
  var i2031 = data
  request.r(i2031[0], i2031[1], 0, i2030, 'target')
  i2030.apply = !!i2031[2]
  i2030.landscapeAnchor = new pc.Vec2( i2031[3], i2031[4] )
  i2030.landscapePos = new pc.Vec2( i2031[5], i2031[6] )
  i2030.landscapeSize = new pc.Vec2( i2031[7], i2031[8] )
  i2030.landscapeScale = i2031[9]
  i2030.portraitAnchor = new pc.Vec2( i2031[10], i2031[11] )
  i2030.portraitPos = new pc.Vec2( i2031[12], i2031[13] )
  i2030.portraitSize = new pc.Vec2( i2031[14], i2031[15] )
  i2030.portraitScale = i2031[16]
  i2030.keepScale = !!i2031[17]
  return i2030
}

Deserializers["CherryGame.ResponsiveUI+TextEntry"] = function (request, data, root) {
  var i2034 = root || request.c( 'CherryGame.ResponsiveUI+TextEntry' )
  var i2035 = data
  request.r(i2035[0], i2035[1], 0, i2034, 'target')
  i2034.landscapeSize = i2035[2]
  i2034.portraitSize = i2035[3]
  return i2034
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i2036 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i2037 = data
  i2036.cullTransparentMesh = !!i2037[0]
  return i2036
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i2038 = root || request.c( 'UnityEngine.UI.Image' )
  var i2039 = data
  request.r(i2039[0], i2039[1], 0, i2038, 'm_Sprite')
  i2038.m_Type = i2039[2]
  i2038.m_PreserveAspect = !!i2039[3]
  i2038.m_FillCenter = !!i2039[4]
  i2038.m_FillMethod = i2039[5]
  i2038.m_FillAmount = i2039[6]
  i2038.m_FillClockwise = !!i2039[7]
  i2038.m_FillOrigin = i2039[8]
  i2038.m_UseSpriteMesh = !!i2039[9]
  i2038.m_PixelsPerUnitMultiplier = i2039[10]
  request.r(i2039[11], i2039[12], 0, i2038, 'm_Material')
  i2038.m_Maskable = !!i2039[13]
  i2038.m_Color = new pc.Color(i2039[14], i2039[15], i2039[16], i2039[17])
  i2038.m_RaycastTarget = !!i2039[18]
  i2038.m_RaycastPadding = new pc.Vec4( i2039[19], i2039[20], i2039[21], i2039[22] )
  return i2038
}

Deserializers["CherryGame.Hotbar"] = function (request, data, root) {
  var i2040 = root || request.c( 'CherryGame.Hotbar' )
  var i2041 = data
  var i2043 = i2041[0]
  var i2042 = []
  for(var i = 0; i < i2043.length; i += 2) {
  request.r(i2043[i + 0], i2043[i + 1], 2, i2042, '')
  }
  i2040.items = i2042
  var i2045 = i2041[1]
  var i2044 = []
  for(var i = 0; i < i2045.length; i += 2) {
  request.r(i2045[i + 0], i2045[i + 1], 2, i2044, '')
  }
  i2040.slots = i2044
  var i2047 = i2041[2]
  var i2046 = []
  for(var i = 0; i < i2047.length; i += 2) {
  request.r(i2047[i + 0], i2047[i + 1], 2, i2046, '')
  }
  i2040.icons = i2046
  request.r(i2041[3], i2041[4], 0, i2040, 'selector')
  request.r(i2041[5], i2041[6], 0, i2040, 'character')
  request.r(i2041[7], i2041[8], 0, i2040, 'itemNameLabel')
  i2040.selected = i2041[9]
  i2040.labelDuration = i2041[10]
  i2040.slotSize = i2041[11]
  i2040.slotSpacing = i2041[12]
  i2040.iconSize = i2041[13]
  i2040.selectorSize = i2041[14]
  return i2040
}

Deserializers["CherryGame.HotbarSlot"] = function (request, data, root) {
  var i2054 = root || request.c( 'CherryGame.HotbarSlot' )
  var i2055 = data
  request.r(i2055[0], i2055[1], 0, i2054, 'hotbar')
  i2054.index = i2055[2]
  return i2054
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i2056 = root || request.c( 'UnityEngine.UI.Text' )
  var i2057 = data
  i2056.m_FontData = request.d('UnityEngine.UI.FontData', i2057[0], i2056.m_FontData)
  i2056.m_Text = i2057[1]
  request.r(i2057[2], i2057[3], 0, i2056, 'm_Material')
  i2056.m_Maskable = !!i2057[4]
  i2056.m_Color = new pc.Color(i2057[5], i2057[6], i2057[7], i2057[8])
  i2056.m_RaycastTarget = !!i2057[9]
  i2056.m_RaycastPadding = new pc.Vec4( i2057[10], i2057[11], i2057[12], i2057[13] )
  return i2056
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i2058 = root || request.c( 'UnityEngine.UI.FontData' )
  var i2059 = data
  request.r(i2059[0], i2059[1], 0, i2058, 'm_Font')
  i2058.m_FontSize = i2059[2]
  i2058.m_FontStyle = i2059[3]
  i2058.m_BestFit = !!i2059[4]
  i2058.m_MinSize = i2059[5]
  i2058.m_MaxSize = i2059[6]
  i2058.m_Alignment = i2059[7]
  i2058.m_AlignByGeometry = !!i2059[8]
  i2058.m_RichText = !!i2059[9]
  i2058.m_HorizontalOverflow = i2059[10]
  i2058.m_VerticalOverflow = i2059[11]
  i2058.m_LineSpacing = i2059[12]
  return i2058
}

Deserializers["CherryGame.TextOutline"] = function (request, data, root) {
  var i2060 = root || request.c( 'CherryGame.TextOutline' )
  var i2061 = data
  i2060.outlineColor = new pc.Color(i2061[0], i2061[1], i2061[2], i2061[3])
  i2060.thickness = i2061[4]
  i2060.shadow = !!i2061[5]
  i2060.shadowColor = new pc.Color(i2061[6], i2061[7], i2061[8], i2061[9])
  i2060.shadowDir = new pc.Vec2( i2061[10], i2061[11] )
  return i2060
}

Deserializers["CherryGame.VirtualJoystick"] = function (request, data, root) {
  var i2062 = root || request.c( 'CherryGame.VirtualJoystick' )
  var i2063 = data
  request.r(i2063[0], i2063[1], 0, i2062, 'background')
  request.r(i2063[2], i2063[3], 0, i2062, 'knob')
  i2062.deadZone = i2063[4]
  return i2062
}

Deserializers["CherryGame.PlaceButton"] = function (request, data, root) {
  var i2064 = root || request.c( 'CherryGame.PlaceButton' )
  var i2065 = data
  request.r(i2065[0], i2065[1], 0, i2064, 'placer')
  request.r(i2065[2], i2065[3], 0, i2064, 'hotbar')
  request.r(i2065[4], i2065[5], 0, i2064, 'icon')
  request.r(i2065[6], i2065[7], 0, i2064, 'background')
  i2064.pressScale = i2065[8]
  return i2064
}

Deserializers["UnityEngine.UI.RawImage"] = function (request, data, root) {
  var i2066 = root || request.c( 'UnityEngine.UI.RawImage' )
  var i2067 = data
  request.r(i2067[0], i2067[1], 0, i2066, 'm_Texture')
  i2066.m_UVRect = UnityEngine.Rect.MinMaxRect(i2067[2], i2067[3], i2067[4], i2067[5])
  request.r(i2067[6], i2067[7], 0, i2066, 'm_Material')
  i2066.m_Maskable = !!i2067[8]
  i2066.m_Color = new pc.Color(i2067[9], i2067[10], i2067[11], i2067[12])
  i2066.m_RaycastTarget = !!i2067[13]
  i2066.m_RaycastPadding = new pc.Vec4( i2067[14], i2067[15], i2067[16], i2067[17] )
  return i2066
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i2068 = root || request.c( 'UnityEngine.UI.Button' )
  var i2069 = data
  i2068.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i2069[0], i2068.m_OnClick)
  i2068.m_Navigation = request.d('UnityEngine.UI.Navigation', i2069[1], i2068.m_Navigation)
  i2068.m_Transition = i2069[2]
  i2068.m_Colors = request.d('UnityEngine.UI.ColorBlock', i2069[3], i2068.m_Colors)
  i2068.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i2069[4], i2068.m_SpriteState)
  i2068.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i2069[5], i2068.m_AnimationTriggers)
  i2068.m_Interactable = !!i2069[6]
  request.r(i2069[7], i2069[8], 0, i2068, 'm_TargetGraphic')
  return i2068
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i2070 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i2071 = data
  i2070.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i2071[0], i2070.m_PersistentCalls)
  return i2070
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i2072 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i2073 = data
  var i2075 = i2073[0]
  var i2074 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i2075.length; i += 1) {
    i2074.add(request.d('UnityEngine.Events.PersistentCall', i2075[i + 0]));
  }
  i2072.m_Calls = i2074
  return i2072
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i2078 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i2079 = data
  request.r(i2079[0], i2079[1], 0, i2078, 'm_Target')
  i2078.m_TargetAssemblyTypeName = i2079[2]
  i2078.m_MethodName = i2079[3]
  i2078.m_Mode = i2079[4]
  i2078.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i2079[5], i2078.m_Arguments)
  i2078.m_CallState = i2079[6]
  return i2078
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i2080 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i2081 = data
  i2080.m_Mode = i2081[0]
  i2080.m_WrapAround = !!i2081[1]
  request.r(i2081[2], i2081[3], 0, i2080, 'm_SelectOnUp')
  request.r(i2081[4], i2081[5], 0, i2080, 'm_SelectOnDown')
  request.r(i2081[6], i2081[7], 0, i2080, 'm_SelectOnLeft')
  request.r(i2081[8], i2081[9], 0, i2080, 'm_SelectOnRight')
  return i2080
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i2082 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i2083 = data
  i2082.m_NormalColor = new pc.Color(i2083[0], i2083[1], i2083[2], i2083[3])
  i2082.m_HighlightedColor = new pc.Color(i2083[4], i2083[5], i2083[6], i2083[7])
  i2082.m_PressedColor = new pc.Color(i2083[8], i2083[9], i2083[10], i2083[11])
  i2082.m_SelectedColor = new pc.Color(i2083[12], i2083[13], i2083[14], i2083[15])
  i2082.m_DisabledColor = new pc.Color(i2083[16], i2083[17], i2083[18], i2083[19])
  i2082.m_ColorMultiplier = i2083[20]
  i2082.m_FadeDuration = i2083[21]
  return i2082
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i2084 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i2085 = data
  request.r(i2085[0], i2085[1], 0, i2084, 'm_HighlightedSprite')
  request.r(i2085[2], i2085[3], 0, i2084, 'm_PressedSprite')
  request.r(i2085[4], i2085[5], 0, i2084, 'm_SelectedSprite')
  request.r(i2085[6], i2085[7], 0, i2084, 'm_DisabledSprite')
  return i2084
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i2086 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i2087 = data
  i2086.m_NormalTrigger = i2087[0]
  i2086.m_HighlightedTrigger = i2087[1]
  i2086.m_PressedTrigger = i2087[2]
  i2086.m_SelectedTrigger = i2087[3]
  i2086.m_DisabledTrigger = i2087[4]
  return i2086
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i2088 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i2089 = data
  i2088.m_Alpha = i2089[0]
  i2088.m_Interactable = !!i2089[1]
  i2088.m_BlocksRaycasts = !!i2089[2]
  i2088.m_IgnoreParentGroups = !!i2089[3]
  i2088.enabled = !!i2089[4]
  return i2088
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i2090 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i2091 = data
  request.r(i2091[0], i2091[1], 0, i2090, 'clip')
  request.r(i2091[2], i2091[3], 0, i2090, 'outputAudioMixerGroup')
  i2090.playOnAwake = !!i2091[4]
  i2090.loop = !!i2091[5]
  i2090.time = i2091[6]
  i2090.volume = i2091[7]
  i2090.pitch = i2091[8]
  i2090.enabled = !!i2091[9]
  return i2090
}

Deserializers["CherryGame.LunaController"] = function (request, data, root) {
  var i2092 = root || request.c( 'CherryGame.LunaController' )
  var i2093 = data
  i2092.endCardTime = i2093[0]
  i2092.endCardAfterBlocks = i2093[1]
  i2092.startTimerAfterReady = !!i2093[2]
  i2092.titleText = i2093[3]
  i2092.endCardAutoCtaDelay = i2093[4]
  i2092.endCardAutoCta = !!i2093[5]
  i2092.ctaText = i2093[6]
  i2092.showInGameCta = !!i2093[7]
  request.r(i2093[8], i2093[9], 0, i2092, 'imageCard')
  request.r(i2093[10], i2093[11], 0, i2092, 'bgm')
  i2092.bgmVolume = i2093[12]
  request.r(i2093[13], i2093[14], 0, i2092, 'bgmSource')
  request.r(i2093[15], i2093[16], 0, i2092, 'endCardRoot')
  request.r(i2093[17], i2093[18], 0, i2092, 'endCardGroup')
  request.r(i2093[19], i2093[20], 0, i2092, 'titleLabel')
  request.r(i2093[21], i2093[22], 0, i2092, 'ctaLabel')
  request.r(i2093[23], i2093[24], 0, i2092, 'ctaButton')
  request.r(i2093[25], i2093[26], 0, i2092, 'backgroundButton')
  request.r(i2093[27], i2093[28], 0, i2092, 'imageCard1')
  request.r(i2093[29], i2093[30], 0, i2092, 'ctaRect')
  request.r(i2093[31], i2093[32], 0, i2092, 'inGameCta')
  request.r(i2093[33], i2093[34], 0, i2092, 'inGameCtaLabel')
  request.r(i2093[35], i2093[36], 0, i2092, 'placer')
  request.r(i2093[37], i2093[38], 0, i2092, 'playerController')
  var i2095 = i2093[39]
  var i2094 = []
  for(var i = 0; i < i2095.length; i += 2) {
  request.r(i2095[i + 0], i2095[i + 1], 2, i2094, '')
  }
  i2092.hideOnEnd = i2094
  var i2097 = i2093[40]
  var i2096 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i2097.length; i += 2) {
  request.r(i2097[i + 0], i2097[i + 1], 1, i2096, '')
  }
  i2092.CTA = i2096
  return i2092
}

Deserializers["CherryGame.GameAudio"] = function (request, data, root) {
  var i2102 = root || request.c( 'CherryGame.GameAudio' )
  var i2103 = data
  request.r(i2103[0], i2103[1], 0, i2102, 'source')
  var i2105 = i2103[2]
  var i2104 = []
  for(var i = 0; i < i2105.length; i += 2) {
  request.r(i2105[i + 0], i2105[i + 1], 2, i2104, '')
  }
  i2102.placeClips = i2104
  request.r(i2103[3], i2103[4], 0, i2102, 'clickClip')
  i2102.sfxVolume = i2103[5]
  i2102.pitchRange = new pc.Vec2( i2103[6], i2103[7] )
  return i2102
}

Deserializers["CherryGame.IntroCard"] = function (request, data, root) {
  var i2108 = root || request.c( 'CherryGame.IntroCard' )
  var i2109 = data
  i2108.introText = i2109[0]
  i2108.readyText = i2109[1]
  i2108.animDuration = i2109[2]
  request.r(i2109[3], i2109[4], 0, i2108, 'card')
  request.r(i2109[5], i2109[6], 0, i2108, 'minimizedSlot')
  request.r(i2109[7], i2109[8], 0, i2108, 'content')
  request.r(i2109[9], i2109[10], 0, i2108, 'dim')
  request.r(i2109[11], i2109[12], 0, i2108, 'readyButton')
  request.r(i2109[13], i2109[14], 0, i2108, 'cardButton')
  request.r(i2109[15], i2109[16], 0, i2108, 'titleLabel')
  request.r(i2109[17], i2109[18], 0, i2108, 'readyLabel')
  request.r(i2109[19], i2109[20], 0, i2108, 'luna')
  request.r(i2109[21], i2109[22], 0, i2108, 'tutorial')
  return i2108
}

Deserializers["CherryGame.PulseScale"] = function (request, data, root) {
  var i2110 = root || request.c( 'CherryGame.PulseScale' )
  var i2111 = data
  i2110.amount = i2111[0]
  i2110.speed = i2111[1]
  return i2110
}

Deserializers["CherryGame.Tutorial"] = function (request, data, root) {
  var i2112 = root || request.c( 'CherryGame.Tutorial' )
  var i2113 = data
  i2112.tutorialEnabled = !!i2113[0]
  i2112.includeMoveStep = !!i2113[1]
  i2112.hintSelect = i2113[2]
  i2112.hintPlace = i2113[3]
  i2112.hintLook = i2113[4]
  i2112.hintMove = i2113[5]
  request.r(i2113[6], i2113[7], 0, i2112, 'hand')
  request.r(i2113[8], i2113[9], 0, i2112, 'handImage')
  request.r(i2113[10], i2113[11], 0, i2112, 'hintLabel')
  request.r(i2113[12], i2113[13], 0, i2112, 'group')
  request.r(i2113[14], i2113[15], 0, i2112, 'hotbar')
  request.r(i2113[16], i2113[17], 0, i2112, 'firstSlot')
  request.r(i2113[18], i2113[19], 0, i2112, 'joystick')
  request.r(i2113[20], i2113[21], 0, i2112, 'placeButton')
  request.r(i2113[22], i2113[23], 0, i2112, 'cam')
  request.r(i2113[24], i2113[25], 0, i2112, 'player')
  request.r(i2113[26], i2113[27], 0, i2112, 'placer')
  request.r(i2113[28], i2113[29], 0, i2112, 'infinity')
  request.r(i2113[30], i2113[31], 0, i2112, 'infinityLabel')
  request.r(i2113[32], i2113[33], 0, i2112, 'dim')
  i2112.highlightTarget = !!i2113[34]
  i2112.highlightSortingOrder = i2113[35]
  i2112.dimDuringLook = !!i2113[36]
  i2112.handSortingOrder = i2113[37]
  i2112.infinityCycle = i2113[38]
  i2112.infinityScale = i2113[39]
  i2112.joystickRadius = i2113[40]
  i2112.tapRotation = i2113[41]
  i2112.tapOffset = new pc.Vec2( i2113[42], i2113[43] )
  i2112.tapCycle = i2113[44]
  i2112.lookStartPixels = i2113[45]
  i2112.moveStartInput = i2113[46]
  return i2112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i2114 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i2115 = data
  i2114.ambientIntensity = i2115[0]
  i2114.reflectionIntensity = i2115[1]
  i2114.ambientMode = i2115[2]
  i2114.ambientLight = new pc.Color(i2115[3], i2115[4], i2115[5], i2115[6])
  i2114.ambientSkyColor = new pc.Color(i2115[7], i2115[8], i2115[9], i2115[10])
  i2114.ambientGroundColor = new pc.Color(i2115[11], i2115[12], i2115[13], i2115[14])
  i2114.ambientEquatorColor = new pc.Color(i2115[15], i2115[16], i2115[17], i2115[18])
  i2114.fogColor = new pc.Color(i2115[19], i2115[20], i2115[21], i2115[22])
  i2114.fogEndDistance = i2115[23]
  i2114.fogStartDistance = i2115[24]
  i2114.fogDensity = i2115[25]
  i2114.fog = !!i2115[26]
  request.r(i2115[27], i2115[28], 0, i2114, 'skybox')
  i2114.fogMode = i2115[29]
  var i2117 = i2115[30]
  var i2116 = []
  for(var i = 0; i < i2117.length; i += 1) {
    i2116.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i2117[i + 0]) );
  }
  i2114.lightmaps = i2116
  i2114.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i2115[31], i2114.lightProbes)
  i2114.lightmapsMode = i2115[32]
  i2114.mixedBakeMode = i2115[33]
  i2114.environmentLightingMode = i2115[34]
  i2114.ambientProbe = new pc.SphericalHarmonicsL2(i2115[35])
  request.r(i2115[36], i2115[37], 0, i2114, 'customReflection')
  request.r(i2115[38], i2115[39], 0, i2114, 'defaultReflection')
  i2114.defaultReflectionMode = i2115[40]
  i2114.defaultReflectionResolution = i2115[41]
  i2114.sunLightObjectId = i2115[42]
  i2114.pixelLightCount = i2115[43]
  i2114.defaultReflectionHDR = !!i2115[44]
  i2114.hasLightDataAsset = !!i2115[45]
  i2114.hasManualGenerate = !!i2115[46]
  return i2114
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i2120 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i2121 = data
  request.r(i2121[0], i2121[1], 0, i2120, 'lightmapColor')
  request.r(i2121[2], i2121[3], 0, i2120, 'lightmapDirection')
  request.r(i2121[4], i2121[5], 0, i2120, 'shadowMask')
  return i2120
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i2122 = root || new UnityEngine.LightProbes()
  var i2123 = data
  return i2122
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i2130 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i2131 = data
  var i2133 = i2131[0]
  var i2132 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i2133.length; i += 1) {
    i2132.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i2133[i + 0]));
  }
  i2130.ShaderCompilationErrors = i2132
  i2130.name = i2131[1]
  i2130.guid = i2131[2]
  var i2135 = i2131[3]
  var i2134 = []
  for(var i = 0; i < i2135.length; i += 1) {
    i2134.push( i2135[i + 0] );
  }
  i2130.shaderDefinedKeywords = i2134
  var i2137 = i2131[4]
  var i2136 = []
  for(var i = 0; i < i2137.length; i += 1) {
    i2136.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i2137[i + 0]) );
  }
  i2130.passes = i2136
  var i2139 = i2131[5]
  var i2138 = []
  for(var i = 0; i < i2139.length; i += 1) {
    i2138.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i2139[i + 0]) );
  }
  i2130.usePasses = i2138
  var i2141 = i2131[6]
  var i2140 = []
  for(var i = 0; i < i2141.length; i += 1) {
    i2140.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i2141[i + 0]) );
  }
  i2130.defaultParameterValues = i2140
  request.r(i2131[7], i2131[8], 0, i2130, 'unityFallbackShader')
  i2130.readDepth = !!i2131[9]
  i2130.hasDepthOnlyPass = !!i2131[10]
  i2130.isCreatedByShaderGraph = !!i2131[11]
  i2130.disableBatching = !!i2131[12]
  i2130.compiled = !!i2131[13]
  return i2130
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i2144 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i2145 = data
  i2144.shaderName = i2145[0]
  i2144.errorMessage = i2145[1]
  return i2144
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i2150 = root || new pc.UnityShaderPass()
  var i2151 = data
  i2150.id = i2151[0]
  i2150.subShaderIndex = i2151[1]
  i2150.name = i2151[2]
  i2150.passType = i2151[3]
  i2150.grabPassTextureName = i2151[4]
  i2150.usePass = !!i2151[5]
  i2150.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[6], i2150.zTest)
  i2150.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[7], i2150.zWrite)
  i2150.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[8], i2150.culling)
  i2150.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2151[9], i2150.blending)
  i2150.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i2151[10], i2150.alphaBlending)
  i2150.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[11], i2150.colorWriteMask)
  i2150.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[12], i2150.offsetUnits)
  i2150.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[13], i2150.offsetFactor)
  i2150.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[14], i2150.stencilRef)
  i2150.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[15], i2150.stencilReadMask)
  i2150.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2151[16], i2150.stencilWriteMask)
  i2150.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2151[17], i2150.stencilOp)
  i2150.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2151[18], i2150.stencilOpFront)
  i2150.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i2151[19], i2150.stencilOpBack)
  var i2153 = i2151[20]
  var i2152 = []
  for(var i = 0; i < i2153.length; i += 1) {
    i2152.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i2153[i + 0]) );
  }
  i2150.tags = i2152
  var i2155 = i2151[21]
  var i2154 = []
  for(var i = 0; i < i2155.length; i += 1) {
    i2154.push( i2155[i + 0] );
  }
  i2150.passDefinedKeywords = i2154
  var i2157 = i2151[22]
  var i2156 = []
  for(var i = 0; i < i2157.length; i += 1) {
    i2156.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i2157[i + 0]) );
  }
  i2150.passDefinedKeywordGroups = i2156
  var i2159 = i2151[23]
  var i2158 = []
  for(var i = 0; i < i2159.length; i += 1) {
    i2158.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2159[i + 0]) );
  }
  i2150.variants = i2158
  var i2161 = i2151[24]
  var i2160 = []
  for(var i = 0; i < i2161.length; i += 1) {
    i2160.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i2161[i + 0]) );
  }
  i2150.excludedVariants = i2160
  i2150.hasDepthReader = !!i2151[25]
  return i2150
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i2162 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i2163 = data
  i2162.val = i2163[0]
  i2162.name = i2163[1]
  return i2162
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i2164 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i2165 = data
  i2164.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2165[0], i2164.src)
  i2164.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2165[1], i2164.dst)
  i2164.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2165[2], i2164.op)
  return i2164
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i2166 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i2167 = data
  i2166.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2167[0], i2166.pass)
  i2166.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2167[1], i2166.fail)
  i2166.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2167[2], i2166.zFail)
  i2166.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i2167[3], i2166.comp)
  return i2166
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i2170 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i2171 = data
  i2170.name = i2171[0]
  i2170.value = i2171[1]
  return i2170
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i2174 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i2175 = data
  var i2177 = i2175[0]
  var i2176 = []
  for(var i = 0; i < i2177.length; i += 1) {
    i2176.push( i2177[i + 0] );
  }
  i2174.keywords = i2176
  i2174.hasDiscard = !!i2175[1]
  return i2174
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i2180 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i2181 = data
  i2180.passId = i2181[0]
  i2180.subShaderIndex = i2181[1]
  var i2183 = i2181[2]
  var i2182 = []
  for(var i = 0; i < i2183.length; i += 1) {
    i2182.push( i2183[i + 0] );
  }
  i2180.keywords = i2182
  i2180.vertexProgram = i2181[3]
  i2180.fragmentProgram = i2181[4]
  i2180.exportedForWebGl2 = !!i2181[5]
  i2180.readDepth = !!i2181[6]
  return i2180
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i2186 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i2187 = data
  request.r(i2187[0], i2187[1], 0, i2186, 'shader')
  i2186.pass = i2187[2]
  return i2186
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i2190 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i2191 = data
  i2190.name = i2191[0]
  i2190.type = i2191[1]
  i2190.value = new pc.Vec4( i2191[2], i2191[3], i2191[4], i2191[5] )
  i2190.textureValue = i2191[6]
  i2190.shaderPropertyFlag = i2191[7]
  return i2190
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i2192 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i2193 = data
  i2192.name = i2193[0]
  request.r(i2193[1], i2193[2], 0, i2192, 'texture')
  i2192.aabb = i2193[3]
  i2192.vertices = i2193[4]
  i2192.triangles = i2193[5]
  i2192.textureRect = UnityEngine.Rect.MinMaxRect(i2193[6], i2193[7], i2193[8], i2193[9])
  i2192.packedRect = UnityEngine.Rect.MinMaxRect(i2193[10], i2193[11], i2193[12], i2193[13])
  i2192.border = new pc.Vec4( i2193[14], i2193[15], i2193[16], i2193[17] )
  i2192.transparency = i2193[18]
  i2192.bounds = i2193[19]
  i2192.pixelsPerUnit = i2193[20]
  i2192.textureWidth = i2193[21]
  i2192.textureHeight = i2193[22]
  i2192.nativeSize = new pc.Vec2( i2193[23], i2193[24] )
  i2192.pivot = new pc.Vec2( i2193[25], i2193[26] )
  i2192.textureRectOffset = new pc.Vec2( i2193[27], i2193[28] )
  return i2192
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i2194 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i2195 = data
  i2194.name = i2195[0]
  return i2194
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i2196 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i2197 = data
  i2196.name = i2197[0]
  i2196.ascent = i2197[1]
  i2196.originalLineHeight = i2197[2]
  i2196.fontSize = i2197[3]
  var i2199 = i2197[4]
  var i2198 = []
  for(var i = 0; i < i2199.length; i += 1) {
    i2198.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i2199[i + 0]) );
  }
  i2196.characterInfo = i2198
  request.r(i2197[5], i2197[6], 0, i2196, 'texture')
  i2196.originalFontSize = i2197[7]
  return i2196
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i2202 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i2203 = data
  i2202.index = i2203[0]
  i2202.advance = i2203[1]
  i2202.bearing = i2203[2]
  i2202.glyphWidth = i2203[3]
  i2202.glyphHeight = i2203[4]
  i2202.minX = i2203[5]
  i2202.maxX = i2203[6]
  i2202.minY = i2203[7]
  i2202.maxY = i2203[8]
  i2202.uvBottomLeftX = i2203[9]
  i2202.uvBottomLeftY = i2203[10]
  i2202.uvBottomRightX = i2203[11]
  i2202.uvBottomRightY = i2203[12]
  i2202.uvTopLeftX = i2203[13]
  i2202.uvTopLeftY = i2203[14]
  i2202.uvTopRightX = i2203[15]
  i2202.uvTopRightY = i2203[16]
  return i2202
}

Deserializers["CherryGame.ItemDefinition"] = function (request, data, root) {
  var i2204 = root || request.c( 'CherryGame.ItemDefinition' )
  var i2205 = data
  i2204.displayName = i2205[0]
  request.r(i2205[1], i2205[2], 0, i2204, 'icon')
  request.r(i2205[3], i2205[4], 0, i2204, 'heldPrefab')
  i2204.heldPosition = new pc.Vec3( i2205[5], i2205[6], i2205[7] )
  i2204.heldEuler = new pc.Vec3( i2205[8], i2205[9], i2205[10] )
  i2204.heldScale = i2205[11]
  i2204.placeable = !!i2205[12]
  i2204.shape = i2205[13]
  request.r(i2205[14], i2205[15], 0, i2204, 'placeSound')
  return i2204
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i2206 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i2207 = data
  var i2209 = i2207[0]
  var i2208 = []
  for(var i = 0; i < i2209.length; i += 1) {
    i2208.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i2209[i + 0]) );
  }
  i2206.files = i2208
  i2206.componentToPrefabIds = i2207[1]
  return i2206
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i2212 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i2213 = data
  i2212.path = i2213[0]
  request.r(i2213[1], i2213[2], 0, i2212, 'unityObject')
  return i2212
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i2214 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i2215 = data
  var i2217 = i2215[0]
  var i2216 = []
  for(var i = 0; i < i2217.length; i += 1) {
    i2216.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i2217[i + 0]) );
  }
  i2214.scriptsExecutionOrder = i2216
  var i2219 = i2215[1]
  var i2218 = []
  for(var i = 0; i < i2219.length; i += 1) {
    i2218.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i2219[i + 0]) );
  }
  i2214.sortingLayers = i2218
  var i2221 = i2215[2]
  var i2220 = []
  for(var i = 0; i < i2221.length; i += 1) {
    i2220.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i2221[i + 0]) );
  }
  i2214.cullingLayers = i2220
  i2214.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i2215[3], i2214.timeSettings)
  i2214.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i2215[4], i2214.physicsSettings)
  i2214.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i2215[5], i2214.physics2DSettings)
  i2214.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2215[6], i2214.qualitySettings)
  i2214.enableRealtimeShadows = !!i2215[7]
  i2214.enableAutoInstancing = !!i2215[8]
  i2214.enableStaticBatching = !!i2215[9]
  i2214.enableDynamicBatching = !!i2215[10]
  i2214.usePreservativeDynamicBatching = !!i2215[11]
  i2214.lightmapEncodingQuality = i2215[12]
  i2214.desiredColorSpace = i2215[13]
  var i2223 = i2215[14]
  var i2222 = []
  for(var i = 0; i < i2223.length; i += 1) {
    i2222.push( i2223[i + 0] );
  }
  i2214.allTags = i2222
  return i2214
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i2226 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i2227 = data
  i2226.name = i2227[0]
  i2226.value = i2227[1]
  return i2226
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i2230 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i2231 = data
  i2230.id = i2231[0]
  i2230.name = i2231[1]
  i2230.value = i2231[2]
  return i2230
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i2234 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i2235 = data
  i2234.id = i2235[0]
  i2234.name = i2235[1]
  return i2234
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i2236 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i2237 = data
  i2236.fixedDeltaTime = i2237[0]
  i2236.maximumDeltaTime = i2237[1]
  i2236.timeScale = i2237[2]
  i2236.maximumParticleTimestep = i2237[3]
  return i2236
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i2238 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i2239 = data
  i2238.gravity = new pc.Vec3( i2239[0], i2239[1], i2239[2] )
  i2238.defaultSolverIterations = i2239[3]
  i2238.bounceThreshold = i2239[4]
  i2238.autoSyncTransforms = !!i2239[5]
  i2238.autoSimulation = !!i2239[6]
  var i2241 = i2239[7]
  var i2240 = []
  for(var i = 0; i < i2241.length; i += 1) {
    i2240.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i2241[i + 0]) );
  }
  i2238.collisionMatrix = i2240
  return i2238
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i2244 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i2245 = data
  i2244.enabled = !!i2245[0]
  i2244.layerId = i2245[1]
  i2244.otherLayerId = i2245[2]
  return i2244
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i2246 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i2247 = data
  request.r(i2247[0], i2247[1], 0, i2246, 'material')
  i2246.gravity = new pc.Vec2( i2247[2], i2247[3] )
  i2246.positionIterations = i2247[4]
  i2246.velocityIterations = i2247[5]
  i2246.velocityThreshold = i2247[6]
  i2246.maxLinearCorrection = i2247[7]
  i2246.maxAngularCorrection = i2247[8]
  i2246.maxTranslationSpeed = i2247[9]
  i2246.maxRotationSpeed = i2247[10]
  i2246.baumgarteScale = i2247[11]
  i2246.baumgarteTOIScale = i2247[12]
  i2246.timeToSleep = i2247[13]
  i2246.linearSleepTolerance = i2247[14]
  i2246.angularSleepTolerance = i2247[15]
  i2246.defaultContactOffset = i2247[16]
  i2246.autoSimulation = !!i2247[17]
  i2246.queriesHitTriggers = !!i2247[18]
  i2246.queriesStartInColliders = !!i2247[19]
  i2246.callbacksOnDisable = !!i2247[20]
  i2246.reuseCollisionCallbacks = !!i2247[21]
  i2246.autoSyncTransforms = !!i2247[22]
  var i2249 = i2247[23]
  var i2248 = []
  for(var i = 0; i < i2249.length; i += 1) {
    i2248.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i2249[i + 0]) );
  }
  i2246.collisionMatrix = i2248
  return i2246
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i2252 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i2253 = data
  i2252.enabled = !!i2253[0]
  i2252.layerId = i2253[1]
  i2252.otherLayerId = i2253[2]
  return i2252
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i2254 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i2255 = data
  var i2257 = i2255[0]
  var i2256 = []
  for(var i = 0; i < i2257.length; i += 1) {
    i2256.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i2257[i + 0]) );
  }
  i2254.qualityLevels = i2256
  var i2259 = i2255[1]
  var i2258 = []
  for(var i = 0; i < i2259.length; i += 1) {
    i2258.push( i2259[i + 0] );
  }
  i2254.names = i2258
  i2254.shadows = i2255[2]
  i2254.anisotropicFiltering = i2255[3]
  i2254.antiAliasing = i2255[4]
  i2254.lodBias = i2255[5]
  i2254.shadowCascades = i2255[6]
  i2254.shadowDistance = i2255[7]
  i2254.shadowmaskMode = i2255[8]
  i2254.shadowProjection = i2255[9]
  i2254.shadowResolution = i2255[10]
  i2254.softParticles = !!i2255[11]
  i2254.softVegetation = !!i2255[12]
  i2254.activeColorSpace = i2255[13]
  i2254.desiredColorSpace = i2255[14]
  i2254.masterTextureLimit = i2255[15]
  i2254.maxQueuedFrames = i2255[16]
  i2254.particleRaycastBudget = i2255[17]
  i2254.pixelLightCount = i2255[18]
  i2254.realtimeReflectionProbes = !!i2255[19]
  i2254.shadowCascade2Split = i2255[20]
  i2254.shadowCascade4Split = new pc.Vec3( i2255[21], i2255[22], i2255[23] )
  i2254.streamingMipmapsActive = !!i2255[24]
  i2254.vSyncCount = i2255[25]
  i2254.asyncUploadBufferSize = i2255[26]
  i2254.asyncUploadTimeSlice = i2255[27]
  i2254.billboardsFaceCameraPosition = !!i2255[28]
  i2254.shadowNearPlaneOffset = i2255[29]
  i2254.streamingMipmapsMemoryBudget = i2255[30]
  i2254.maximumLODLevel = i2255[31]
  i2254.streamingMipmapsAddAllCameras = !!i2255[32]
  i2254.streamingMipmapsMaxLevelReduction = i2255[33]
  i2254.streamingMipmapsRenderersPerFrame = i2255[34]
  i2254.resolutionScalingFixedDPIFactor = i2255[35]
  i2254.streamingMipmapsMaxFileIORequests = i2255[36]
  i2254.currentQualityLevel = i2255[37]
  return i2254
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i2264 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i2265 = data
  i2264.weight = i2265[0]
  i2264.vertices = i2265[1]
  i2264.normals = i2265[2]
  i2264.tangents = i2265[3]
  return i2264
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i2266 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i2267 = data
  request.r(i2267[0], i2267[1], 0, i2266, 'm_ObjectArgument')
  i2266.m_ObjectArgumentAssemblyTypeName = i2267[2]
  i2266.m_IntArgument = i2267[3]
  i2266.m_FloatArgument = i2267[4]
  i2266.m_StringArgument = i2267[5]
  i2266.m_BoolArgument = !!i2267[6]
  return i2266
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Textures.Cubemap":{"name":0,"atlasId":1,"mipmapCount":2,"hdr":3,"size":4,"anisoLevel":5,"filterMode":6,"rects":7,"wrapU":8,"wrapV":9},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"47":[48],"49":[48],"50":[48],"51":[48],"52":[48],"53":[48],"54":[55],"56":[7],"57":[58],"59":[58],"60":[58],"61":[58],"62":[58],"63":[58],"64":[65],"66":[65],"67":[65],"68":[65],"69":[65],"70":[65],"71":[65],"72":[65],"73":[65],"74":[65],"75":[65],"76":[65],"77":[65],"78":[7],"79":[11],"80":[81],"82":[81],"23":[22],"34":[31],"83":[22],"84":[27,22],"85":[11],"86":[27,22],"87":[22],"88":[22],"89":[11,22],"90":[22,27],"91":[92],"93":[92],"94":[92],"95":[22],"96":[22],"25":[23],"28":[27,22],"97":[22],"24":[23],"98":[22],"99":[22],"100":[22],"101":[22],"102":[22],"103":[22],"104":[22],"105":[22],"106":[22],"36":[27,22],"107":[22],"108":[22],"109":[22],"110":[22],"31":[27,22],"111":[22],"112":[20],"113":[20],"21":[20],"114":[20],"115":[7],"116":[7]}

Deserializers.types = ["UnityEngine.Transform","UnityEngine.MonoBehaviour","CherryGame.BlockCharacter","CherryGame.ThirdPersonController","CherryGame.VirtualJoystick","CherryGame.VoxelWorld","CherryGame.BlockPlacer","UnityEngine.Camera","CherryGame.Hotbar","UnityEngine.MeshFilter","UnityEngine.Mesh","UnityEngine.MeshRenderer","UnityEngine.Material","UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Cubemap","UnityEngine.AudioListener","CherryGame.ThirdPersonCamera","UnityEngine.Light","UnityEngine.EventSystems.UIBehaviour","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.RectTransform","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.UI.GraphicRaycaster","CherryGame.ResponsiveUI","UnityEngine.CanvasRenderer","UnityEngine.UI.Image","UnityEngine.Sprite","CherryGame.ItemDefinition","UnityEngine.UI.Text","CherryGame.HotbarSlot","UnityEngine.Font","CherryGame.TextOutline","CherryGame.PlaceButton","UnityEngine.UI.RawImage","UnityEngine.UI.Button","UnityEngine.CanvasGroup","UnityEngine.AudioSource","UnityEngine.AudioClip","CherryGame.LunaController","UnityEngine.GameObject","CherryGame.GameAudio","CherryGame.IntroCard","CherryGame.Tutorial","CherryGame.PulseScale","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.SkinnedMeshRenderer","UnityEngine.FlareLayer","UnityEngine.CharacterJoint","UnityEngine.Rigidbody","UnityEngine.ConfigurableJoint","UnityEngine.ConstantForce","UnityEngine.FixedJoint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","TMPro.TextContainer","TMPro.TextMeshPro","TMPro.TextMeshProUGUI","Unity.VisualScripting.SceneVariables","Unity.VisualScripting.Variables","Unity.VisualScripting.ScriptMachine","Unity.VisualScripting.StateMachine","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RectMask2D","UnityEngine.UI.ScrollRect","UnityEngine.UI.Scrollbar","UnityEngine.UI.Slider","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "6000.0.78f1";

Deserializers.productName = "CBBW2_V27";

Deserializers.lunaInitializationTime = "10/05/2026 07:56:23";

Deserializers.lunaDaysRunning = "1.0";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "CBBW2_V27_YenTTH_DatDV";

Deserializers.lunaAppID = "39768";

Deserializers.projectId = "6b8a2d1e308826145a4f31bd50ba709f";

Deserializers.packagesInfo = "com.unity.timeline: 1.8.12\ncom.unity.ugui: 2.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "True";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1738";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4166";

Deserializers.runtimeAnalysisExcludedModules = "physics3d, physics2d, particle-system, reflection, mecanim-wasm";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isLunaCompilerV2Used = "False";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "Android";

Deserializers.applicationIdentifier = "com.DefaultCompany.CBBW2_V27";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = false;

Deserializers.buildID = "fc03d366-9e56-4b58-b927-30872f0d8cfa";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["Unity","VisualScripting","RuntimeVSUsageUtility","RuntimeInitializeOnLoadBeforeSceneLoad"],["UnityEngine","AI","NavMesh","ClearPreUpdateListeners"]],[],[],[["UnityEngine","Timeline","AnimatorBindingCache","ResetStaticsOnLoad"],["UnityEngine","Timeline","TrackAsset","ResetStaticsOnLoad"],["UnityEngine","Timeline","AnimationPreviewUtilities","ResetStaticsOnLoad"]]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

