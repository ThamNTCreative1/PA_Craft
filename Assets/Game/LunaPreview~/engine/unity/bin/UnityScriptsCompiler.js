if ( TRACE ) { TRACE( JSON.parse( '["CherryGame.BlockCharacter#SetLayerRecursive","CherryGame.BlockCharacter#HeldItem#get","CherryGame.BlockCharacter#init","CherryGame.BlockCharacter#SetMoveSpeed","CherryGame.BlockCharacter#Swing","CherryGame.BlockCharacter#SetHeldItem","CherryGame.BlockCharacter#LateUpdate","CherryGame.BlockPlacer#HasTarget#get","CherryGame.BlockPlacer#init","CherryGame.BlockPlacer#Start","CherryGame.BlockPlacer#Update","CherryGame.BlockPlacer#CurrentItem","CherryGame.BlockPlacer#UpdateTarget","CherryGame.BlockPlacer#BaseOffset","CherryGame.BlockPlacer#CanPlaceAt","CherryGame.BlockPlacer#TryPlace","CherryGame.GameAudio#init","CherryGame.GameAudio#Awake","CherryGame.GameAudio#OnDestroy","CherryGame.GameAudio#SetMuted","CherryGame.GameAudio#PlayPlace","CherryGame.GameAudio#PlayClick","CherryGame.GameAudio#Play","CherryGame.Hotbar#SelectedItem#get","CherryGame.Hotbar#init","CherryGame.Hotbar#Relayout","CherryGame.Hotbar#Start","CherryGame.Hotbar#Refresh","CherryGame.Hotbar#Deselect","CherryGame.Hotbar#Select","CherryGame.Hotbar#Update","CherryGame.HotbarSlot#OnPointerDown","CherryGame.IntroCard#IsOpen#get","CherryGame.IntroCard#init","CherryGame.IntroCard#Start","CherryGame.IntroCard#OnReady","CherryGame.IntroCard#OnCardClicked","CherryGame.IntroCard#AnimateTo","CherryGame.IntroCard#Update","CherryGame.IntroCard#TargetScale","CherryGame.IntroCard#Apply","CherryGame.ItemDefinition#init","CherryGame.LunaController#EaseOutBack","CherryGame.LunaController#CtaLocked#get","CherryGame.LunaController#init","CherryGame.LunaController#StartGameplayTimer","CherryGame.LunaController#Start","CherryGame.LunaController#OnBlockPlaced","CherryGame.LunaController#OnDestroy","CherryGame.LunaController#OnLunaPause","CherryGame.LunaController#OnLunaResume","CherryGame.LunaController#OnLunaMute","CherryGame.LunaController#OnLunaUnmute","CherryGame.LunaController#Update","CherryGame.LunaController#ShowEndCard","CherryGame.LunaController#Install","CherryGame.LunaController#ClickCTA","CherryGame.PlaceButton#init","CherryGame.PlaceButton#Start","CherryGame.PlaceButton#OnDestroy","CherryGame.PlaceButton#OnItemChanged","CherryGame.PlaceButton#OnPointerDown","CherryGame.PlaceButton#OnPointerUp","CherryGame.PlaceButton#Update","CherryGame.PopIn#init","CherryGame.PopIn#Awake","CherryGame.PopIn#Update","CherryGame.PulseScale#init","CherryGame.PulseScale#Update","CherryGame.ResponsiveUI#IsPortrait#get","CherryGame.ResponsiveUI#init","CherryGame.ResponsiveUI#Awake","CherryGame.ResponsiveUI#Update","CherryGame.ResponsiveUI#Apply","CherryGame.ResponsiveUI.RectEntry#init","CherryGame.ResponsiveUI.TextEntry#init","CherryGame.TextOutline#init","CherryGame.TextOutline#init","CherryGame.TextOutline#Awake","CherryGame.TextOutline#Build","CherryGame.TextOutline#OnEnable","CherryGame.TextOutline#OnDisable","CherryGame.TextOutline#SetCopiesActive","CherryGame.TextOutline#LateUpdate","CherryGame.TextOutline#Sync","CherryGame.Tutorial#init","CherryGame.Tutorial#Start","CherryGame.Tutorial#Begin","CherryGame.Tutorial#SetPaused","CherryGame.Tutorial#GoTo","CherryGame.Tutorial#Highlight","CherryGame.Tutorial#Update","CherryGame.Tutorial#AnimateHand","CherryGame.Tutorial#TapAt","CherryGame.Tutorial#SetHandAlpha","CherryGame.ThirdPersonCamera#init","CherryGame.ThirdPersonCamera#Start","CherryGame.ThirdPersonCamera#LateUpdate","CherryGame.ThirdPersonCamera#HandleDrag","CherryGame.ThirdPersonController#init","CherryGame.ThirdPersonController#SetInputEnabled","CherryGame.ThirdPersonController#Awake","CherryGame.ThirdPersonController#Start","CherryGame.ThirdPersonController#Update","CherryGame.ThirdPersonController#Respawn","CherryGame.VirtualJoystick#init","CherryGame.VirtualJoystick#Awake","CherryGame.VirtualJoystick#OnPointerDown","CherryGame.VirtualJoystick#OnDrag","CherryGame.VirtualJoystick#OnPointerUp","CherryGame.VirtualJoystick#OnDisable","CherryGame.VoxelWorld#init","CherryGame.VoxelWorld#Key","CherryGame.VoxelWorld#PlacedCount#get","CherryGame.VoxelWorld#Awake","CherryGame.VoxelWorld#OnDestroy","CherryGame.VoxelWorld#EnsureInit","CherryGame.VoxelWorld#Index","CherryGame.VoxelWorld#InBounds","CherryGame.VoxelWorld#SurfaceAt","CherryGame.VoxelWorld#WalkableAt","CherryGame.VoxelWorld#MaxWalkable","CherryGame.VoxelWorld#ColumnSupport","CherryGame.VoxelWorld#MaxSupport","CherryGame.VoxelWorld#IsSolid","CherryGame.VoxelWorld#AddPlaced","CherryGame.VoxelWorld#TryGetPlacedTop","CherryGame.VoxelWorld#Raycast"]' ) ); }
/**
 * @version 1.0.9775.24824
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*CherryGame.BlockCharacter start.*/
    /** @namespace CherryGame */

    /**
     * Animation thủ tục kiểu Minecraft (đung đưa tay chân, vung tay khi đặt khối) + cầm vật phẩm ở tay phải.
     *
     * @public
     * @class CherryGame.BlockCharacter
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.BlockCharacter", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            methods: {
                /*CherryGame.BlockCharacter.SetLayerRecursive:static start.*/
                SetLayerRecursive: function (go, layer) {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#SetLayerRecursive", this ); }

                    var $t;
                    go.layer = layer;
                    $t = Bridge.getEnumerator(go.transform);
                    try {
                        while ($t.moveNext()) {
                            var c = Bridge.cast($t.Current, UnityEngine.Transform);
                            CherryGame.BlockCharacter.SetLayerRecursive(c.gameObject, layer);
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                },
                /*CherryGame.BlockCharacter.SetLayerRecursive:static end.*/


            }
        },
        fields: {
            head: null,
            body: null,
            rightArm: null,
            leftArm: null,
            rightLeg: null,
            leftLeg: null,
            handSocket: null,
            walkSwing: 0,
            walkCycleSpeed: 0,
            idleSway: 0,
            holdArmPitch: 0,
            equipDuration: 0,
            swingDuration: 0,
            speed: 0,
            smoothSpeed: 0,
            phase: 0,
            equipT: 0,
            swingT: 0,
            held: null,
            heldItem: null
        },
        props: {
            HeldItem: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#HeldItem#get", this ); }

                    return this.heldItem;
                }
            }
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#init", this ); }

                this.walkSwing = 42.0;
                this.walkCycleSpeed = 10.0;
                this.idleSway = 3.0;
                this.holdArmPitch = -20.0;
                this.equipDuration = 0.25;
                this.swingDuration = 0.25;
                this.equipT = 1.0;
                this.swingT = 1.0;
            }
        },
        methods: {
            /*CherryGame.BlockCharacter.SetMoveSpeed start.*/
            SetMoveSpeed: function (normalized) {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#SetMoveSpeed", this ); }

                this.speed = Math.max(0, Math.min(1, normalized));
            },
            /*CherryGame.BlockCharacter.SetMoveSpeed end.*/

            /*CherryGame.BlockCharacter.Swing start.*/
            /**
             * Vung tay phải (khi đặt khối).
             *
             * @instance
             * @public
             * @this CherryGame.BlockCharacter
             * @memberof CherryGame.BlockCharacter
             * @return  {void}
             */
            Swing: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#Swing", this ); }

                this.swingT = 0.0;
            },
            /*CherryGame.BlockCharacter.Swing end.*/

            /*CherryGame.BlockCharacter.SetHeldItem start.*/
            SetHeldItem: function (item) {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#SetHeldItem", this ); }

                if (UnityEngine.GameObject.op_Inequality(this.held, null)) {
                    UnityEngine.MonoBehaviour.Destroy(this.held);
                }
                this.held = null;
                this.heldItem = item;
                this.equipT = 0.0;
                if (item == null || UnityEngine.GameObject.op_Equality(item.heldPrefab, null) || UnityEngine.Component.op_Equality(this.handSocket, null)) {
                    return;
                }
                this.held = UnityEngine.Object.Instantiate(UnityEngine.GameObject, item.heldPrefab, this.handSocket);
                this.held.name = "Held_" + (item.displayName || "");
                this.held.transform.localPosition = item.heldPosition.$clone();
                this.held.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( item.heldEuler.x, item.heldEuler.y, item.heldEuler.z );
                this.held.transform.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( item.heldScale );
                CherryGame.BlockCharacter.SetLayerRecursive(this.held, this.gameObject.layer);
            },
            /*CherryGame.BlockCharacter.SetHeldItem end.*/

            /*CherryGame.BlockCharacter.LateUpdate start.*/
            LateUpdate: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockCharacter#LateUpdate", this ); }

                var dt = UnityEngine.Time.deltaTime;
                this.smoothSpeed = UnityEngine.Mathf.MoveTowards(this.smoothSpeed, this.speed, dt * 6.0);
                this.phase += dt * this.walkCycleSpeed * UnityEngine.Mathf.Max(this.smoothSpeed, 0.0001);
                this.equipT = UnityEngine.Mathf.Min(1.0, this.equipT + dt / UnityEngine.Mathf.Max(0.01, this.equipDuration));
                this.swingT = UnityEngine.Mathf.Min(1.0, this.swingT + dt / UnityEngine.Mathf.Max(0.01, this.swingDuration));

                var swing = Math.sin(this.phase) * this.walkSwing * this.smoothSpeed;
                var t = UnityEngine.Time.time;
                var sway = Math.sin(t * 1.3) * this.idleSway;

                if (UnityEngine.Component.op_Inequality(this.rightLeg, null)) {
                    this.rightLeg.localRotation = new pc.Quat().setFromEulerAngles_Unity( swing, 0, 0 );
                }
                if (UnityEngine.Component.op_Inequality(this.leftLeg, null)) {
                    this.leftLeg.localRotation = new pc.Quat().setFromEulerAngles_Unity( -swing, 0, 0 );
                }

                var holding = UnityEngine.GameObject.op_Inequality(this.held, null);
                var equipDip = Math.sin(this.equipT * UnityEngine.Mathf.PI) * 35.0;
                var swingArm = -Math.sin(this.swingT * UnityEngine.Mathf.PI) * 70.0;
                var rightPitch = holding ? this.holdArmPitch - swing * 0.35 + equipDip : -swing * 0.8 + equipDip * 0.5;
                rightPitch += swingArm;
                if (UnityEngine.Component.op_Inequality(this.rightArm, null)) {
                    this.rightArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( rightPitch, 0, 2.0 + sway );
                }
                if (UnityEngine.Component.op_Inequality(this.leftArm, null)) {
                    this.leftArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( swing * 0.8, 0, -2.0 - sway );
                }
                if (UnityEngine.Component.op_Inequality(this.head, null)) {
                    this.head.localRotation = new pc.Quat().setFromEulerAngles_Unity( Math.sin(t * 0.7) * 2.0, Math.sin(t * 0.4) * 4.0, 0 );
                }
            },
            /*CherryGame.BlockCharacter.LateUpdate end.*/


        }
    });
    /*CherryGame.BlockCharacter end.*/

    /*CherryGame.BlockPlacer start.*/
    /**
     * Ngắm bằng tâm giữa màn hình (raycast voxel) và đặt khối đang cầm xuống thế giới.
     Hiện khung viền ở ô sẽ đặt. Không dùng Physics – tương thích Luna.
     *
     * @public
     * @class CherryGame.BlockPlacer
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.BlockPlacer", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            cam: null,
            world: null,
            hotbar: null,
            character: null,
            player: null,
            outline: null,
            placedRoot: null,
            reach: 0,
            maxBlocks: 0,
            playerRadius: 0,
            playerHeight: 0,
            aimViewport: null,
            OnPlaced: null,
            PlacedCount: 0,
            hasTarget: false,
            tx: 0,
            ty: 0,
            tz: 0,
            tOffset: 0
        },
        props: {
            HasTarget: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#HasTarget#get", this ); }

                    return this.hasTarget;
                }
            }
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#init", this ); }

                this.aimViewport = new UnityEngine.Vector2();
                this.reach = 6.0;
                this.maxBlocks = 300;
                this.playerRadius = 0.3;
                this.playerHeight = 1.8;
                this.aimViewport = new pc.Vec2( 0.5, 0.5 );
            }
        },
        methods: {
            /*CherryGame.BlockPlacer.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#Start", this ); }

                if (UnityEngine.Component.op_Equality(this.cam, null)) {
                    this.cam = UnityEngine.Camera.main;
                }
                if (UnityEngine.MonoBehaviour.op_Equality(this.world, null)) {
                    this.world = CherryGame.VoxelWorld.Instance;
                }
                if (UnityEngine.Component.op_Inequality(this.outline, null)) {
                    this.outline.gameObject.SetActive(false);
                }
            },
            /*CherryGame.BlockPlacer.Start end.*/

            /*CherryGame.BlockPlacer.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#Update", this ); }

                this.UpdateTarget();
            },
            /*CherryGame.BlockPlacer.Update end.*/

            /*CherryGame.BlockPlacer.CurrentItem start.*/
            CurrentItem: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#CurrentItem", this ); }

                var it = UnityEngine.MonoBehaviour.op_Inequality(this.hotbar, null) ? this.hotbar.SelectedItem : null;
                if (it == null || !it.placeable || UnityEngine.GameObject.op_Equality(it.heldPrefab, null)) {
                    return null;
                }
                return it;
            },
            /*CherryGame.BlockPlacer.CurrentItem end.*/

            /*CherryGame.BlockPlacer.UpdateTarget start.*/
            UpdateTarget: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#UpdateTarget", this ); }

                this.hasTarget = false;
                var it = this.CurrentItem();
                if (it != null && UnityEngine.Component.op_Inequality(this.cam, null) && UnityEngine.MonoBehaviour.op_Inequality(this.world, null) && UnityEngine.Component.op_Inequality(this.player, null)) {
                    var ray = this.cam.ViewportPointToRay(new pc.Vec3( this.aimViewport.x, this.aimViewport.y, 0.0 ));
                    var maxDist = pc.Vec3.distance( this.cam.transform.position, this.player.position ) + this.reach + 1.0;
                    var hx = { }, hy = { }, hz = { }, nx = { }, ny = { }, nz = { };
                    if (this.world.Raycast(ray.origin.$clone(), ray.direction.$clone(), maxDist, hx, hy, hz, nx, ny, nz)) {
                        var px = (hx.v + nx.v) | 0, py = (hy.v + ny.v) | 0, pz = (hz.v + nz.v) | 0;
                        if ((nx.v !== 0 || ny.v !== 0 || nz.v !== 0) && this.CanPlaceAt(it, px, py, pz)) {
                            this.hasTarget = true;
                            this.tx = px;
                            this.ty = py;
                            this.tz = pz;
                            this.tOffset = this.BaseOffset(px, py, pz);
                        }
                    }
                }
                if (UnityEngine.Component.op_Inequality(this.outline, null)) {
                    if (this.outline.gameObject.activeSelf !== this.hasTarget) {
                        this.outline.gameObject.SetActive(this.hasTarget);
                    }
                    if (this.hasTarget) {
                        var door = it.shape === CherryGame.PlaceShape.Door;
                        var slab = it.shape === CherryGame.PlaceShape.Slab;
                        var h = door ? 2.0 : slab ? 0.5 : 1.0;
                        this.outline.position = new pc.Vec3( this.tx + 0.5, this.ty + this.tOffset + h * 0.5, this.tz + 0.5 );
                        this.outline.localScale = new pc.Vec3( 1.0, h, 1.0 );
                    }
                }
            },
            /*CherryGame.BlockPlacer.UpdateTarget end.*/

            /*CherryGame.BlockPlacer.BaseOffset start.*/
            /**
             * Độ lệch để khối nằm khít trên mặt đỡ bên dưới (phiến, nền nửa khối, khối đã lệch).
             *
             * @instance
             * @private
             * @this CherryGame.BlockPlacer
             * @memberof CherryGame.BlockPlacer
             * @param   {number}    x    
             * @param   {number}    y    
             * @param   {number}    z
             * @return  {number}
             */
            BaseOffset: function (x, y, z) {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#BaseOffset", this ); }

                var below = { };
                if (this.world.TryGetPlacedTop(x, ((y - 1) | 0), z, below)) {
                    var o = below.v - y;
                    return (o < 0.0 && o > -1.0) ? o : 0.0;
                }
                var g = this.world.SurfaceAt(x + 0.5, z + 0.5);
                if (((y - 1) | 0) < g) {
                    var o1 = g - y;
                    return (o1 < 0.0 && o1 > -1.0) ? o1 : 0.0;
                }
                return 0.0;
            },
            /*CherryGame.BlockPlacer.BaseOffset end.*/

            /*CherryGame.BlockPlacer.CanPlaceAt start.*/
            CanPlaceAt: function (it, x, y, z) {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#CanPlaceAt", this ); }

                if (!this.world.InBounds(x, z)) {
                    return false;
                }
                if (this.world.IsSolid(x, y, z)) {
                    return false;
                }
                var door = it.shape === CherryGame.PlaceShape.Door;
                if (door && this.world.IsSolid(x, ((y + 1) | 0), z)) {
                    return false;
                }
                // tầm với
                var c = new pc.Vec3( x + 0.5, y + 0.5, z + 0.5 );
                var p = this.player.position.$clone().add( pc.Vec3.UP.clone().clone().scale( 1.0 ) );
                if ((c.$clone().sub( p )).lengthSq() > this.reach * this.reach) {
                    return false;
                }
                // không đặt đè lên nhân vật
                var top = y + (door ? 2.0 : 1.0);
                var pp = this.player.position.$clone();
                var overlapX = x < pp.x + this.playerRadius && ((x + 1) | 0) > pp.x - this.playerRadius;
                var overlapZ = z < pp.z + this.playerRadius && ((z + 1) | 0) > pp.z - this.playerRadius;
                var overlapY = y < pp.y + this.playerHeight && top > pp.y + 0.01;
                if (overlapX && overlapZ && overlapY) {
                    return false;
                }
                return true;
            },
            /*CherryGame.BlockPlacer.CanPlaceAt end.*/

            /*CherryGame.BlockPlacer.TryPlace start.*/
            /**
             * Gọi từ nút Đặt khối.
             *
             * @instance
             * @public
             * @this CherryGame.BlockPlacer
             * @memberof CherryGame.BlockPlacer
             * @return  {boolean}
             */
            TryPlace: function () {
if ( TRACE ) { TRACE( "CherryGame.BlockPlacer#TryPlace", this ); }

                var it = this.CurrentItem();
                if (it == null || !this.hasTarget || this.PlacedCount >= this.maxBlocks) {
                    return false;
                }

                var pos = new UnityEngine.Vector3();
                var rot = pc.Quat.IDENTITY.clone();
                var height = 1.0;
                var oy = this.tOffset;
                if (it.shape === CherryGame.PlaceShape.Slab) {
                    pos = new pc.Vec3( this.tx + 0.5, this.ty + oy + 0.5, this.tz + 0.5 );
                    height = 0.5;
                } else if (it.shape === CherryGame.PlaceShape.Door) {
                    pos = new pc.Vec3( this.tx + 0.5, this.ty + oy + 1.0, this.tz + 0.5 );
                    // cửa quay về phía nhân vật (bội số 90 độ)
                    var yaw = Math.round(this.player.eulerAngles.y / 90.0) * 90.0;
                    rot = new pc.Quat().setFromEulerAngles_Unity( 0.0, yaw, 0.0 );
                } else {
                    pos = new pc.Vec3( this.tx + 0.5, this.ty + oy + 0.5, this.tz + 0.5 );
                }

                var go = UnityEngine.Object.Instantiate$3(UnityEngine.GameObject, it.heldPrefab, pos, rot, this.placedRoot);
                go.name = (it.displayName || "") + "_" + this.PlacedCount;
                go.AddComponent(CherryGame.PopIn);

                this.world.AddPlaced(this.tx, this.ty, this.tz, this.ty + oy + height);
                if (it.shape === CherryGame.PlaceShape.Door) {
                    this.world.AddPlaced(this.tx, ((this.ty + 1) | 0), this.tz, this.ty + oy + 2.0);
                }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.character, null)) {
                    this.character.Swing();
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                    CherryGame.GameAudio.Instance.PlayPlace(it.placeSound);
                }
                this.PlacedCount = (this.PlacedCount + 1) | 0;
                if (!Bridge.staticEquals(this.OnPlaced, null)) {
                    this.OnPlaced();
                }
                this.UpdateTarget();
                return true;
            },
            /*CherryGame.BlockPlacer.TryPlace end.*/


        }
    });
    /*CherryGame.BlockPlacer end.*/

    /*CherryGame.GameAudio start.*/
    /**
     * Phát SFX (đặt khối, click UI). Gắn 1 lần trong scene.
     *
     * @public
     * @class CherryGame.GameAudio
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.GameAudio", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null
            }
        },
        fields: {
            source: null,
            placeClips: null,
            clickClip: null,
            sfxVolume: 0,
            pitchRange: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#init", this ); }

                this.pitchRange = new UnityEngine.Vector2();
                this.sfxVolume = 0.9;
                this.pitchRange = new pc.Vec2( 0.9, 1.1 );
            }
        },
        methods: {
            /*CherryGame.GameAudio.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#Awake", this ); }

                CherryGame.GameAudio.Instance = this;
                if (UnityEngine.Component.op_Equality(this.source, null)) {
                    this.source = this.GetComponent(UnityEngine.AudioSource);
                }
            },
            /*CherryGame.GameAudio.Awake end.*/

            /*CherryGame.GameAudio.OnDestroy start.*/
            OnDestroy: function () {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#OnDestroy", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(CherryGame.GameAudio.Instance, this)) {
                    CherryGame.GameAudio.Instance = null;
                }
            },
            /*CherryGame.GameAudio.OnDestroy end.*/

            /*CherryGame.GameAudio.SetMuted start.*/
            SetMuted: function (muted) {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#SetMuted", this ); }

                if (UnityEngine.Component.op_Inequality(this.source, null)) {
                    this.source.mute = muted;
                }
            },
            /*CherryGame.GameAudio.SetMuted end.*/

            /*CherryGame.GameAudio.PlayPlace start.*/
            PlayPlace: function (overrideClip) {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#PlayPlace", this ); }

                var clip = overrideClip;
                if (clip == null && this.placeClips != null && this.placeClips.length > 0) {
                    clip = this.placeClips[UnityEngine.Random.Range(0, this.placeClips.length)];
                }
                this.Play(clip, UnityEngine.Random.Range$1(this.pitchRange.x, this.pitchRange.y));
            },
            /*CherryGame.GameAudio.PlayPlace end.*/

            /*CherryGame.GameAudio.PlayClick start.*/
            PlayClick: function () {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#PlayClick", this ); }

                this.Play(this.clickClip, 1.0);
            },
            /*CherryGame.GameAudio.PlayClick end.*/

            /*CherryGame.GameAudio.Play start.*/
            Play: function (clip, pitch) {
if ( TRACE ) { TRACE( "CherryGame.GameAudio#Play", this ); }

                if (UnityEngine.Component.op_Equality(this.source, null) || clip == null) {
                    return;
                }
                this.source.pitch = pitch;
                this.source.PlayOneShot$1(clip, this.sfxVolume);
            },
            /*CherryGame.GameAudio.Play end.*/


        }
    });
    /*CherryGame.GameAudio end.*/
    /** @namespace System */

    /**
     * @memberof System
     * @callback System.Action
     * @param   {CherryGame.ItemDefinition}    arg
     * @return  {void}
     */


    /*CherryGame.Hotbar start.*/
    /**
     * Hotbar 9 ô kiểu Minecraft. Chạm/bấm vào ô để chọn (trong editor: thêm phím 1–9 và lăn chuột).
     *
     * @public
     * @class CherryGame.Hotbar
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.Hotbar", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            items: null,
            slots: null,
            icons: null,
            selector: null,
            character: null,
            itemNameLabel: null,
            selected: 0,
            labelDuration: 0,
            slotSize: 0,
            slotSpacing: 0,
            iconSize: 0,
            selectorSize: 0,
            /**
             * Gọi mỗi khi đổi vật phẩm đang cầm.
             *
             * @instance
             * @public
             * @memberof CherryGame.Hotbar
             * @type System.Action
             */
            OnSelected: null,
            labelTimer: 0,
            labelRenderer: null
        },
        props: {
            SelectedItem: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#SelectedItem#get", this ); }

                    return this.selected >= 0 && this.selected < this.items.length ? this.items[this.selected] : null;
                }
            }
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#init", this ); }

                this.items = System.Array.init(9, null, CherryGame.ItemDefinition);
                this.slots = System.Array.init(9, null, UnityEngine.RectTransform);
                this.icons = System.Array.init(9, null, UnityEngine.UI.Image);
                this.selected = -1;
                this.labelDuration = 2.0;
                this.slotSize = 100.0;
                this.slotSpacing = 100.0;
                this.iconSize = 78.0;
                this.selectorSize = 120.0;
            }
        },
        methods: {
            /*CherryGame.Hotbar.Relayout start.*/
            /**
             * Xếp các ô thẳng hàng, căn giữa theo slotSpacing (chỉ chạy khi gọi từ menu, không ép lúc chơi).
             *
             * @instance
             * @public
             * @this CherryGame.Hotbar
             * @memberof CherryGame.Hotbar
             * @return  {void}
             */
            Relayout: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Relayout", this ); }

                var n = this.slots.length;
                var start = ((-(((n - 1) | 0))) | 0) * this.slotSpacing * 0.5;
                for (var i = 0; i < n; i = (i + 1) | 0) {
                    if (UnityEngine.Component.op_Equality(this.slots[i], null)) {
                        continue;
                    }
                    this.slots[i].anchoredPosition = new pc.Vec2( start + i * this.slotSpacing, 0.0 );
                    this.slots[i].sizeDelta = new pc.Vec2( this.slotSize, this.slotSize );
                    if (i < this.icons.length && UnityEngine.MonoBehaviour.op_Inequality(this.icons[i], null)) {
                        this.icons[i].rectTransform.sizeDelta = new pc.Vec2( this.iconSize, this.iconSize );
                    }
                }
                if (UnityEngine.Component.op_Inequality(this.selector, null)) {
                    this.selector.sizeDelta = new pc.Vec2( this.selectorSize, this.selectorSize );
                    if (n > 0 && UnityEngine.Component.op_Inequality(this.slots[0], null)) {
                        this.selector.anchoredPosition = this.slots[Math.max(0, Math.min(this.selected, ((n - 1) | 0)))].anchoredPosition.$clone();
                    }
                }
            },
            /*CherryGame.Hotbar.Relayout end.*/

            /*CherryGame.Hotbar.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Start", this ); }

                for (var i = 0; i < this.slots.length; i = (i + 1) | 0) {
                    if (UnityEngine.Component.op_Equality(this.slots[i], null)) {
                        continue;
                    }
                    var s = this.slots[i].GetComponent(CherryGame.HotbarSlot);
                    if (UnityEngine.MonoBehaviour.op_Equality(s, null)) {
                        s = this.slots[i].gameObject.AddComponent(CherryGame.HotbarSlot);
                    }
                    s.hotbar = this;
                    s.index = i;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.itemNameLabel, null)) {
                    this.labelRenderer = this.itemNameLabel.canvasRenderer;
                }
                this.Refresh();
                if (this.selected < 0) {
                    this.Deselect();
                } else {
                    this.Select(this.selected);
                }
            },
            /*CherryGame.Hotbar.Start end.*/

            /*CherryGame.Hotbar.Refresh start.*/
            Refresh: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Refresh", this ); }

                for (var i = 0; i < this.icons.length; i = (i + 1) | 0) {
                    if (UnityEngine.MonoBehaviour.op_Equality(this.icons[i], null)) {
                        continue;
                    }
                    var it = i < this.items.length ? this.items[i] : null;
                    var has = it != null && it.icon != null;
                    this.icons[i].sprite = has ? it.icon : null;
                    this.icons[i].enabled = has;
                }
            },
            /*CherryGame.Hotbar.Refresh end.*/

            /*CherryGame.Hotbar.Deselect start.*/
            /**
             * Bỏ chọn: tay không, ẩn khung chọn.
             *
             * @instance
             * @public
             * @this CherryGame.Hotbar
             * @memberof CherryGame.Hotbar
             * @return  {void}
             */
            Deselect: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Deselect", this ); }

                this.selected = -1;
                if (UnityEngine.Component.op_Inequality(this.selector, null)) {
                    this.selector.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.character, null)) {
                    this.character.SetHeldItem(null);
                }
                if (!Bridge.staticEquals(this.OnSelected, null)) {
                    this.OnSelected(null);
                }
            },
            /*CherryGame.Hotbar.Deselect end.*/

            /*CherryGame.Hotbar.Select start.*/
            Select: function (index) {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Select", this ); }

                var n = this.slots.length;
                if (n === 0) {
                    return;
                }
                var changed = this.selected !== ((((index % n) + n) | 0)) % n;
                this.selected = ((((index % n) + n) | 0)) % n;
                if (UnityEngine.Component.op_Inequality(this.selector, null) && !this.selector.gameObject.activeSelf) {
                    this.selector.gameObject.SetActive(true);
                }
                if (changed && UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                    CherryGame.GameAudio.Instance.PlayClick();
                }
                if (UnityEngine.Component.op_Inequality(this.selector, null) && UnityEngine.Component.op_Inequality(this.slots[this.selected], null)) {
                    this.selector.anchoredPosition = this.slots[this.selected].anchoredPosition.$clone();
                }
                var it = this.SelectedItem;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.character, null)) {
                    this.character.SetHeldItem(it);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.itemNameLabel, null)) {
                    this.itemNameLabel.text = it != null ? it.displayName : "";
                    this.labelTimer = this.labelDuration;
                    if (UnityEngine.Component.op_Inequality(this.labelRenderer, null)) {
                        this.labelRenderer.SetAlpha(1.0);
                    }
                }
                if (!Bridge.staticEquals(this.OnSelected, null)) {
                    this.OnSelected(it);
                }
            },
            /*CherryGame.Hotbar.Select end.*/

            /*CherryGame.Hotbar.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.Hotbar#Update", this ); }

                if (this.labelTimer > 0.0 && UnityEngine.Component.op_Inequality(this.labelRenderer, null)) {
                    this.labelTimer -= UnityEngine.Time.deltaTime;
                    this.labelRenderer.SetAlpha(Math.max(0, Math.min(1, this.labelTimer / 0.5)));
                }
            },
            /*CherryGame.Hotbar.Update end.*/


        }
    });
    /*CherryGame.Hotbar end.*/

    /*CherryGame.HotbarSlot start.*/
    Bridge.define("CherryGame.HotbarSlot", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler],
        fields: {
            hotbar: null,
            index: 0
        },
        alias: ["OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown"],
        methods: {
            /*CherryGame.HotbarSlot.OnPointerDown start.*/
            OnPointerDown: function (e) {
if ( TRACE ) { TRACE( "CherryGame.HotbarSlot#OnPointerDown", this ); }

                if (UnityEngine.Object.op_Implicit(this.hotbar)) {
                    this.hotbar.Select(this.index);
                }
            },
            /*CherryGame.HotbarSlot.OnPointerDown end.*/


        }
    });
    /*CherryGame.HotbarSlot end.*/

    /*CherryGame.IntroCard start.*/
    /**
     * Card mở đầu "Let's complete this house!" + nút Ready.
     Bấm Ready: card thu nhỏ mượt về góc trên phải thành nút; bấm nút đó để mở lại card.
     *
     * @public
     * @class CherryGame.IntroCard
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.IntroCard", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            introText: null,
            readyText: null,
            animDuration: 0,
            card: null,
            minimizedSlot: null,
            content: null,
            dim: null,
            readyButton: null,
            cardButton: null,
            titleLabel: null,
            readyLabel: null,
            luna: null,
            tutorial: null,
            open: false,
            started: false,
            animating: false,
            t: 0,
            from: 0,
            to: 0,
            openPos: null,
            openScale: 0,
            dimAlpha: 0,
            idle: 0
        },
        props: {
            IsOpen: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#IsOpen#get", this ); }

                    return this.open;
                }
            }
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#init", this ); }

                this.openPos = new UnityEngine.Vector3();
                this.introText = "Let's complete this house!";
                this.readyText = "READY!";
                this.animDuration = 0.55;
                this.open = true;
                this.openScale = 1.0;
                this.dimAlpha = 0.6;
            }
        },
        methods: {
            /*CherryGame.IntroCard.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#Start", this ); }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.titleLabel, null)) {
                    this.titleLabel.text = this.introText;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.readyLabel, null)) {
                    this.readyLabel.text = this.readyText;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.readyButton, null)) {
                    this.readyButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OnReady));
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.cardButton, null)) {
                    this.cardButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OnCardClicked));
                }
                if (UnityEngine.Component.op_Inequality(this.card, null)) {
                    this.openPos = this.card.localPosition.$clone();
                    this.openScale = this.card.localScale.x;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                    this.dimAlpha = this.dim.color.a;
                }
                this.t = 0.0;
                this.Apply(0.0);
            },
            /*CherryGame.IntroCard.Start end.*/

            /*CherryGame.IntroCard.OnReady start.*/
            OnReady: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#OnReady", this ); }

                if (this.animating || !this.open) {
                    return;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                    CherryGame.GameAudio.Instance.PlayClick();
                }
                this.AnimateTo(1.0);
                this.open = false;
                if (!this.started) {
                    this.started = true;
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.luna, null)) {
                        this.luna.StartGameplayTimer();
                    }
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.tutorial, null)) {
                        this.tutorial.Begin();
                    }
                }
            },
            /*CherryGame.IntroCard.OnReady end.*/

            /*CherryGame.IntroCard.OnCardClicked start.*/
            OnCardClicked: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#OnCardClicked", this ); }

                if (this.animating) {
                    return;
                }
                if (!this.open) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                        CherryGame.GameAudio.Instance.PlayClick();
                    }
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.tutorial, null)) {
                        this.tutorial.SetPaused(true);
                    }
                    this.open = true;
                    this.AnimateTo(0.0);
                }
            },
            /*CherryGame.IntroCard.OnCardClicked end.*/

            /*CherryGame.IntroCard.AnimateTo start.*/
            AnimateTo: function (target) {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#AnimateTo", this ); }

                this.from = this.t;
                this.to = target;
                this.animating = true;
                if (target < 0.5 && UnityEngine.MonoBehaviour.op_Inequality(this.content, null)) {
                    this.content.gameObject.SetActive(true);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                    this.dim.raycastTarget = true;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.cardButton, null)) {
                    this.cardButton.interactable = false;
                }
            },
            /*CherryGame.IntroCard.AnimateTo end.*/

            /*CherryGame.IntroCard.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#Update", this ); }

                if (this.animating) {
                    var speed = 1.0 / UnityEngine.Mathf.Max(0.05, this.animDuration);
                    this.t = UnityEngine.Mathf.MoveTowards(this.t, this.to, speed * UnityEngine.Time.unscaledDeltaTime);
                    this.Apply(this.t);
                    if (UnityEngine.Mathf.Approximately(this.t, this.to)) {
                        this.animating = false;
                        var minimized = this.to > 0.5;
                        if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                            this.dim.raycastTarget = !minimized;
                        }
                        if (UnityEngine.MonoBehaviour.op_Inequality(this.content, null)) {
                            this.content.gameObject.SetActive(!minimized);
                        }
                        if (UnityEngine.MonoBehaviour.op_Inequality(this.cardButton, null)) {
                            this.cardButton.interactable = minimized;
                        }
                        if (minimized && UnityEngine.MonoBehaviour.op_Inequality(this.tutorial, null)) {
                            this.tutorial.SetPaused(false);
                        }
                    }
                } else if (!this.open && UnityEngine.Component.op_Inequality(this.card, null)) {
                    // nút thu nhỏ "thở" nhẹ để gợi ý bấm được
                    this.idle += UnityEngine.Time.unscaledDeltaTime;
                    // bám theo vị trí slot (đổi ngang/dọc thì slot đổi chỗ)
                    if (UnityEngine.Component.op_Inequality(this.minimizedSlot, null)) {
                        this.card.localPosition = this.minimizedSlot.localPosition.$clone();
                    }
                    var s = this.TargetScale() * (1.0 + Math.sin(this.idle * 3.0) * 0.03);
                    this.card.localScale = new pc.Vec3( s, s, 1.0 );
                }
            },
            /*CherryGame.IntroCard.Update end.*/

            /*CherryGame.IntroCard.TargetScale start.*/
            TargetScale: function () {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#TargetScale", this ); }

                if (UnityEngine.Component.op_Equality(this.card, null) || UnityEngine.Component.op_Equality(this.minimizedSlot, null)) {
                    return 0.3;
                }
                var w = this.card.rect.width;
                return w > 0.0 ? this.minimizedSlot.rect.width / w : 0.3;
            },
            /*CherryGame.IntroCard.TargetScale end.*/

            /*CherryGame.IntroCard.Apply start.*/
            Apply: function (k) {
if ( TRACE ) { TRACE( "CherryGame.IntroCard#Apply", this ); }

                // vị trí: ease in-out; tỉ lệ: ease out có nảy nhẹ khi thu nhỏ xong
                var e = k * k * (3.0 - 2.0 * k);
                e = e * e * (3.0 - 2.0 * e);
                if (UnityEngine.Component.op_Inequality(this.card, null)) {
                    var target = UnityEngine.Component.op_Inequality(this.minimizedSlot, null) ? this.minimizedSlot.localPosition.$clone() : this.openPos.$clone();
                    this.card.localPosition = new pc.Vec3().lerpUnclamped( this.openPos, target, e );
                    var s = UnityEngine.Mathf.LerpUnclamped(this.openScale, this.TargetScale(), e);
                    this.card.localScale = new pc.Vec3( s, s, 1.0 );
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.content, null)) {
                    this.content.alpha = 1.0 - Math.max(0, Math.min(1, k * 2.5));
                    var cs = 1.0 - 0.15 * Math.max(0, Math.min(1, k * 2.0));
                    this.content.transform.localScale = new pc.Vec3( cs, cs, 1.0 );
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                    var c = this.dim.color.$clone();
                    c.a = this.dimAlpha * (1.0 - e);
                    this.dim.color = c.$clone();
                }
            },
            /*CherryGame.IntroCard.Apply end.*/


        }
    });
    /*CherryGame.IntroCard end.*/

    /*CherryGame.ItemDefinition start.*/
    /**
     * Định nghĩa 1 vật phẩm trên hotbar. Thay icon / prefab ở đây khi có asset chính thức.
     *
     * @public
     * @class CherryGame.ItemDefinition
     * @augments UnityEngine.ScriptableObject
     */
    Bridge.define("CherryGame.ItemDefinition", {
        inherits: [UnityEngine.ScriptableObject],
        fields: {
            displayName: null,
            icon: null,
            heldPrefab: null,
            heldPosition: null,
            heldEuler: null,
            heldScale: 0,
            placeable: false,
            shape: 0,
            placeSound: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ItemDefinition#init", this ); }

                this.heldPosition = new UnityEngine.Vector3();
                this.heldEuler = new UnityEngine.Vector3();
                this.displayName = "Item";
                this.heldPosition = new pc.Vec3( 0.0, -0.06, 0.12 );
                this.heldEuler = new pc.Vec3( 0.0, 45.0, 0.0 );
                this.heldScale = 0.3;
                this.placeable = true;
                this.shape = CherryGame.PlaceShape.Cube;
            }
        }
    });
    /*CherryGame.ItemDefinition end.*/

    /*CherryGame.LunaController start.*/
    /**
     * Điều khiển playable cho Luna: thời gian / điều kiện hiện endcard, nút CTA (cài game),
     hiệu ứng block bay ra từ CTA, nhạc nền. Các trường [LunaPlaygroundField] chỉnh được trên Luna Playground.
     *
     * @public
     * @class CherryGame.LunaController
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            methods: {
                /*CherryGame.LunaController.EaseOutBack:static start.*/
                EaseOutBack: function (x) {
if ( TRACE ) { TRACE( "CherryGame.LunaController#EaseOutBack", this ); }

                    x = Math.max(0, Math.min(1, x));
                    var c1 = 1.70158, c3 = 2.70158;
                    return 1.0 + c3 * Math.pow(x - 1.0, 3.0) + c1 * Math.pow(x - 1.0, 2.0);
                },
                /*CherryGame.LunaController.EaseOutBack:static end.*/


            }
        },
        fields: {
            endCardTime: 0,
            endCardAfterBlocks: 0,
            startTimerAfterReady: false,
            titleText: null,
            endCardAutoCtaDelay: 0,
            endCardAutoCta: false,
            ctaText: null,
            showInGameCta: false,
            imageCard: null,
            bgm: null,
            bgmVolume: 0,
            bgmSource: null,
            endCardRoot: null,
            endCardGroup: null,
            titleLabel: null,
            ctaLabel: null,
            ctaButton: null,
            backgroundButton: null,
            imageCard1: null,
            ctaRect: null,
            inGameCta: null,
            inGameCtaLabel: null,
            placer: null,
            CTA: null,
            playerController: null,
            hideOnEnd: null,
            ended: false,
            timerStarted: false,
            timer: 0,
            endTimer: 0,
            blockCtaFired: false,
            autoCtaFired: false
        },
        props: {
            CtaLocked: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#CtaLocked#get", this ); }

                    return this.ended && this.endTimer < this.endCardAutoCtaDelay;
                }
            }
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#init", this ); }

                this.endCardTime = 30.0;
                this.endCardAfterBlocks = 3;
                this.startTimerAfterReady = true;
                this.titleText = "BUILD YOUR DREAM WORLD!";
                this.endCardAutoCtaDelay = 3.0;
                this.endCardAutoCta = true;
                this.ctaText = "PLAY NOW";
                this.showInGameCta = true;
                this.bgmVolume = 0.6;
            }
        },
        methods: {
            /*CherryGame.LunaController.StartGameplayTimer start.*/
            /**
             * Gọi khi người chơi bấm Ready ở card mở đầu.
             *
             * @instance
             * @public
             * @this CherryGame.LunaController
             * @memberof CherryGame.LunaController
             * @return  {void}
             */
            StartGameplayTimer: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#StartGameplayTimer", this ); }

                this.timerStarted = true;
            },
            /*CherryGame.LunaController.StartGameplayTimer end.*/

            /*CherryGame.LunaController.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#Start", this ); }

                if (this.CTA != null) {
                    this.CTA.ForEach(Bridge.fn.bind(this, function (b) {
                        if (UnityEngine.MonoBehaviour.op_Inequality(b, null)) {
                            b.onClick.AddListener(Bridge.fn.cacheBind(this, this.ClickCTA));
                        }
                    }));
                }
                if (UnityEngine.GameObject.op_Inequality(this.endCardRoot, null)) {
                    this.endCardRoot.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.ctaButton, null)) {
                    this.ctaButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.Install));
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.inGameCta, null)) {
                    this.inGameCta.onClick.AddListener(Bridge.fn.cacheBind(this, this.Install));
                    this.inGameCta.gameObject.SetActive(this.showInGameCta);
                }
                if (this.imageCard != null && UnityEngine.MonoBehaviour.op_Inequality(this.imageCard1, null)) {
                    this.imageCard1.sprite = UnityEngine.Sprite.Create(this.imageCard, new UnityEngine.Rect.$ctor1(0, 0, this.imageCard.width, this.imageCard.height), new pc.Vec2( 0.5, 0.5 ));
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.inGameCtaLabel, null)) {
                    this.inGameCtaLabel.text = this.ctaText;
                }

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null)) {
                    this.bgmSource.loop = true;
                    this.bgmSource.playOnAwake = false;
                    this.bgmSource.volume = this.bgmVolume;
                    if (this.bgm != null) {
                        this.bgmSource.clip = this.bgm;
                        this.bgmSource.Play();
                    }
                }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    this.placer.OnPlaced = Bridge.fn.combine(this.placer.OnPlaced, Bridge.fn.cacheBind(this, this.OnBlockPlaced));
                }
                Luna.Unity.LifeCycle.addOnPause(Bridge.fn.cacheBind(this, this.OnLunaPause));
                Luna.Unity.LifeCycle.addOnResume(Bridge.fn.cacheBind(this, this.OnLunaResume));
                Luna.Unity.LifeCycle.addOnMute(Bridge.fn.cacheBind(this, this.OnLunaMute));
                Luna.Unity.LifeCycle.addOnUnmute(Bridge.fn.cacheBind(this, this.OnLunaUnmute));
            },
            /*CherryGame.LunaController.Start end.*/

            /*CherryGame.LunaController.OnBlockPlaced start.*/
            OnBlockPlaced: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnBlockPlaced", this ); }

                if (this.blockCtaFired || this.endCardAfterBlocks <= 0 || UnityEngine.MonoBehaviour.op_Equality(this.placer, null)) {
                    return;
                }
                if (this.placer.PlacedCount >= this.endCardAfterBlocks) {
                    this.blockCtaFired = true;
                    this.Install();
                }
            },
            /*CherryGame.LunaController.OnBlockPlaced end.*/

            /*CherryGame.LunaController.OnDestroy start.*/
            OnDestroy: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnDestroy", this ); }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    this.placer.OnPlaced = Bridge.fn.remove(this.placer.OnPlaced, Bridge.fn.cacheBind(this, this.OnBlockPlaced));
                }
                Luna.Unity.LifeCycle.removeOnPause(Bridge.fn.cacheBind(this, this.OnLunaPause));
                Luna.Unity.LifeCycle.removeOnResume(Bridge.fn.cacheBind(this, this.OnLunaResume));
                Luna.Unity.LifeCycle.removeOnMute(Bridge.fn.cacheBind(this, this.OnLunaMute));
                Luna.Unity.LifeCycle.removeOnUnmute(Bridge.fn.cacheBind(this, this.OnLunaUnmute));
            },
            /*CherryGame.LunaController.OnDestroy end.*/

            /*CherryGame.LunaController.OnLunaPause start.*/
            OnLunaPause: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnLunaPause", this ); }

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null)) {
                    this.bgmSource.Pause();
                }
            },
            /*CherryGame.LunaController.OnLunaPause end.*/

            /*CherryGame.LunaController.OnLunaResume start.*/
            OnLunaResume: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnLunaResume", this ); }

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null) && this.bgmSource.clip != null) {
                    this.bgmSource.UnPause();
                }
            },
            /*CherryGame.LunaController.OnLunaResume end.*/

            /*CherryGame.LunaController.OnLunaMute start.*/
            OnLunaMute: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnLunaMute", this ); }

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null)) {
                    this.bgmSource.mute = true;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                    CherryGame.GameAudio.Instance.SetMuted(true);
                }
            },
            /*CherryGame.LunaController.OnLunaMute end.*/

            /*CherryGame.LunaController.OnLunaUnmute start.*/
            OnLunaUnmute: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#OnLunaUnmute", this ); }

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null)) {
                    this.bgmSource.mute = false;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(CherryGame.GameAudio.Instance, null)) {
                    CherryGame.GameAudio.Instance.SetMuted(false);
                }
            },
            /*CherryGame.LunaController.OnLunaUnmute end.*/

            /*CherryGame.LunaController.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#Update", this ); }

                var dt = UnityEngine.Time.deltaTime;
                if (!this.ended) {
                    if (this.timerStarted || !this.startTimerAfterReady) {
                        this.timer += dt;
                    }
                    var byTime = this.endCardTime > 0.0 && this.timer >= this.endCardTime;
                    if (byTime) {
                        this.ShowEndCard();
                    }
                    return;
                }

                this.endTimer += dt;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.endCardGroup, null)) {
                    this.endCardGroup.alpha = Math.max(0, Math.min(1, this.endTimer / 0.35));
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.titleLabel, null)) {
                    var s = this.endTimer < 0.4 ? pc.math.lerp(0.3, 1.0, CherryGame.LunaController.EaseOutBack(this.endTimer / 0.4)) : 1.0 + Math.sin(this.endTimer * 2.5) * 0.02;
                    this.titleLabel.rectTransform.localScale = new pc.Vec3( s, s, 1.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.ctaRect, null)) {
                    var s1 = 1.0 + Math.sin(this.endTimer * 6.0) * 0.06;
                    this.ctaRect.localScale = new pc.Vec3( s1, s1, 1.0 );
                }
                if (this.endCardAutoCta && !this.autoCtaFired && this.endTimer >= this.endCardAutoCtaDelay) {
                    this.autoCtaFired = true;
                    this.Install();
                }

            },
            /*CherryGame.LunaController.Update end.*/

            /*CherryGame.LunaController.ShowEndCard start.*/
            /**
             * Hiện endcard ngay (có thể gọi từ script khác).
             *
             * @instance
             * @public
             * @this CherryGame.LunaController
             * @memberof CherryGame.LunaController
             * @return  {void}
             */
            ShowEndCard: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#ShowEndCard", this ); }

                if (this.ended) {
                    return;
                }
                this.ended = true;
                this.endTimer = 0.0;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.playerController, null)) {
                    this.playerController.SetInputEnabled(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    this.placer.enabled = false;
                }
                if (this.hideOnEnd != null) {
                    for (var i = 0; i < this.hideOnEnd.length; i = (i + 1) | 0) {
                        if (UnityEngine.GameObject.op_Inequality(this.hideOnEnd[i], null)) {
                            this.hideOnEnd[i].SetActive(false);
                        }
                    }
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.inGameCta, null)) {
                    this.inGameCta.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.titleLabel, null)) {
                    this.titleLabel.text = this.titleText;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.ctaLabel, null)) {
                    this.ctaLabel.text = this.ctaText;
                }
                if (UnityEngine.GameObject.op_Inequality(this.endCardRoot, null)) {
                    this.endCardRoot.SetActive(true);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.endCardGroup, null)) {
                    this.endCardGroup.alpha = 0.0;
                }
                Luna.Unity.LifeCycle.GameEnded();
                this.autoCtaFired = false; // CTA tự động gọi sau endCardAutoCtaDelay giây (xem Update)
            },
            /*CherryGame.LunaController.ShowEndCard end.*/

            /*CherryGame.LunaController.Install start.*/
            Install: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#Install", this ); }

                if (this.CtaLocked) {
                    return;
                }
                Luna.Unity.Playable.InstallFullGame();
            },
            /*CherryGame.LunaController.Install end.*/

            /*CherryGame.LunaController.ClickCTA start.*/
            ClickCTA: function () {
if ( TRACE ) { TRACE( "CherryGame.LunaController#ClickCTA", this ); }

                if (this.CtaLocked) {
                    return;
                }
                Luna.Unity.Playable.InstallFullGame();
            },
            /*CherryGame.LunaController.ClickCTA end.*/


        }
    });
    /*CherryGame.LunaController end.*/

    /*CherryGame.PlaceButton start.*/
    /**
     * Nút "Đặt khối": hiện icon vật phẩm đang cầm, mờ đi khi không có ô hợp lệ.
     *
     * @public
     * @class CherryGame.PlaceButton
     * @augments UnityEngine.MonoBehaviour
     * @implements  UnityEngine.EventSystems.IPointerDownHandler
     * @implements  UnityEngine.EventSystems.IPointerUpHandler
     */
    Bridge.define("CherryGame.PlaceButton", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler],
        fields: {
            placer: null,
            hotbar: null,
            icon: null,
            background: null,
            pressScale: 0,
            rt: null,
            scale: 0,
            targetScale: 0
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#init", this ); }

                this.pressScale = 0.88;
                this.scale = 1.0;
                this.targetScale = 1.0;
            }
        },
        methods: {
            /*CherryGame.PlaceButton.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#Start", this ); }

                this.rt = Bridge.cast(this.transform, UnityEngine.RectTransform);
                if (UnityEngine.MonoBehaviour.op_Inequality(this.hotbar, null)) {
                    this.hotbar.OnSelected = Bridge.fn.combine(this.hotbar.OnSelected, Bridge.fn.cacheBind(this, this.OnItemChanged));
                    this.OnItemChanged(this.hotbar.SelectedItem);
                }
            },
            /*CherryGame.PlaceButton.Start end.*/

            /*CherryGame.PlaceButton.OnDestroy start.*/
            OnDestroy: function () {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#OnDestroy", this ); }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.hotbar, null)) {
                    this.hotbar.OnSelected = Bridge.fn.remove(this.hotbar.OnSelected, Bridge.fn.cacheBind(this, this.OnItemChanged));
                }
            },
            /*CherryGame.PlaceButton.OnDestroy end.*/

            /*CherryGame.PlaceButton.OnItemChanged start.*/
            OnItemChanged: function (it) {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#OnItemChanged", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(this.icon, null)) {
                    return;
                }
                var show = it != null && it.placeable && it.icon != null;
                this.icon.enabled = show;
                if (show) {
                    this.icon.sprite = it.icon;
                }
            },
            /*CherryGame.PlaceButton.OnItemChanged end.*/

            /*CherryGame.PlaceButton.OnPointerDown start.*/
            OnPointerDown: function (e) {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#OnPointerDown", this ); }

                this.targetScale = this.pressScale;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    this.placer.TryPlace();
                }
            },
            /*CherryGame.PlaceButton.OnPointerDown end.*/

            /*CherryGame.PlaceButton.OnPointerUp start.*/
            OnPointerUp: function (e) {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#OnPointerUp", this ); }

                this.targetScale = 1.0;
            },
            /*CherryGame.PlaceButton.OnPointerUp end.*/

            /*CherryGame.PlaceButton.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.PlaceButton#Update", this ); }

                this.scale = pc.math.lerp(this.scale, this.targetScale, 1.0 - UnityEngine.Mathf.Exp(-20.0 * UnityEngine.Time.deltaTime));
                if (UnityEngine.Component.op_Inequality(this.rt, null)) {
                    this.rt.localScale = new pc.Vec3( this.scale, this.scale, 1.0 );
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.background, null) && UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    var c = this.background.color.$clone();
                    c.a = this.placer.HasTarget ? 1.0 : 0.45;
                    this.background.color = c.$clone();
                }
            },
            /*CherryGame.PlaceButton.Update end.*/


        }
    });
    /*CherryGame.PlaceButton end.*/

    /*CherryGame.PlaceShape start.*/
    Bridge.define("CherryGame.PlaceShape", {
        $kind: 6,
        statics: {
            fields: {
                Cube: 0,
                Slab: 1,
                Door: 2
            }
        }
    });
    /*CherryGame.PlaceShape end.*/

    /*CherryGame.PopIn start.*/
    /**
     * Hiệu ứng nảy khi khối vừa được đặt, tự gỡ khi xong.
     *
     * @public
     * @class CherryGame.PopIn
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.PopIn", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            duration: 0,
            t: 0,
            target: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.PopIn#init", this ); }

                this.target = new UnityEngine.Vector3();
                this.duration = 0.18;
            }
        },
        methods: {
            /*CherryGame.PopIn.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.PopIn#Awake", this ); }

                this.target = this.transform.localScale.$clone();
                this.transform.localScale = this.target.$clone().clone().scale( 0.6 );
            },
            /*CherryGame.PopIn.Awake end.*/

            /*CherryGame.PopIn.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.PopIn#Update", this ); }

                this.t += UnityEngine.Time.deltaTime / this.duration;
                var k = this.t >= 1.0 ? 1.0 : 1.0 + Math.sin(this.t * UnityEngine.Mathf.PI) * 0.12;
                this.transform.localScale = this.target.$clone().clone().scale( pc.math.lerp(0.6, 1.0, Math.max(0, Math.min(1, this.t * 1.5))) ).clone().scale( k );
                if (this.t >= 1.0) {
                    this.transform.localScale = this.target.$clone();
                    UnityEngine.Object.Destroy(this);
                }
            },
            /*CherryGame.PopIn.Update end.*/


        }
    });
    /*CherryGame.PopIn end.*/

    /*CherryGame.PulseScale start.*/
    /**
     * Phóng to / thu nhỏ nhẹ liên tục để gợi ý bấm.
     *
     * @public
     * @class CherryGame.PulseScale
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.PulseScale", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            amount: 0,
            speed: 0,
            t: 0
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.PulseScale#init", this ); }

                this.amount = 0.06;
                this.speed = 5.0;
            }
        },
        methods: {
            /*CherryGame.PulseScale.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.PulseScale#Update", this ); }

                this.t += UnityEngine.Time.unscaledDeltaTime;
                var s = 1.0 + Math.sin(this.t * this.speed) * this.amount;
                this.transform.localScale = new pc.Vec3( s, s, 1.0 );
            },
            /*CherryGame.PulseScale.Update end.*/


        }
    });
    /*CherryGame.PulseScale end.*/

    /*CherryGame.ResponsiveUI start.*/
    /**
     * Tự đổi bố cục UI theo màn hình ngang / dọc (playable chạy cả 2 hướng).
     Gắn trên mỗi Canvas: chỉnh CanvasScaler + vị trí/kích thước/scale/font của từng phần tử.
     *
     * @public
     * @class CherryGame.ResponsiveUI
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.ResponsiveUI", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            props: {
                IsPortrait: {
                    get: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI#IsPortrait#get", this ); }

                        return UnityEngine.Screen.height > UnityEngine.Screen.width;
                    }
                }
            }
        },
        fields: {
            scaler: null,
            landscapeReference: null,
            portraitReference: null,
            rects: null,
            texts: null,
            lastW: 0,
            lastH: 0
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI#init", this ); }

                this.landscapeReference = new UnityEngine.Vector2();
                this.portraitReference = new UnityEngine.Vector2();
                this.landscapeReference = new pc.Vec2( 1920, 1080 );
                this.portraitReference = new pc.Vec2( 1080, 1920 );
                this.rects = System.Array.init(0, null, CherryGame.ResponsiveUI.RectEntry);
                this.texts = System.Array.init(0, null, CherryGame.ResponsiveUI.TextEntry);
                this.lastW = -1;
                this.lastH = -1;
            }
        },
        methods: {
            /*CherryGame.ResponsiveUI.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI#Awake", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(this.scaler, null)) {
                    this.scaler = this.GetComponent(UnityEngine.UI.CanvasScaler);
                }
                this.Apply();
            },
            /*CherryGame.ResponsiveUI.Awake end.*/

            /*CherryGame.ResponsiveUI.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI#Update", this ); }

                if (UnityEngine.Screen.width !== this.lastW || UnityEngine.Screen.height !== this.lastH) {
                    this.Apply();
                }
            },
            /*CherryGame.ResponsiveUI.Update end.*/

            /*CherryGame.ResponsiveUI.Apply start.*/
            Apply: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI#Apply", this ); }

                this.lastW = UnityEngine.Screen.width;
                this.lastH = UnityEngine.Screen.height;
                var portrait = this.lastH > this.lastW;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.scaler, null)) {
                    this.scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    this.scaler.referenceResolution = portrait ? this.portraitReference.$clone() : this.landscapeReference.$clone();
                    // ngang: khớp theo chiều cao; dọc: khớp theo chiều rộng
                    this.scaler.matchWidthOrHeight = portrait ? 0.0 : 1.0;
                }
                for (var i = 0; i < this.rects.length; i = (i + 1) | 0) {
                    var e = this.rects[i];
                    if (e == null || UnityEngine.Component.op_Equality(e.target, null) || !e.apply) {
                        continue;
                    }
                    var anchor = portrait ? e.portraitAnchor.$clone() : e.landscapeAnchor.$clone();
                    e.target.anchorMin = anchor.$clone();
                    e.target.anchorMax = anchor.$clone();
                    e.target.anchoredPosition = portrait ? e.portraitPos.$clone() : e.landscapePos.$clone();
                    var size = portrait ? e.portraitSize.$clone() : e.landscapeSize.$clone();
                    if (size.x > 0.0 && size.y > 0.0) {
                        e.target.sizeDelta = size.$clone();
                    }
                    if (!e.keepScale) {
                        var s = portrait ? e.portraitScale : e.landscapeScale;
                        e.target.localScale = new pc.Vec3( s, s, 1.0 );
                    }
                }
                for (var i1 = 0; i1 < this.texts.length; i1 = (i1 + 1) | 0) {
                    var t = this.texts[i1];
                    if (t == null || UnityEngine.MonoBehaviour.op_Equality(t.target, null)) {
                        continue;
                    }
                    t.target.fontSize = portrait ? t.portraitSize : t.landscapeSize;
                }
            },
            /*CherryGame.ResponsiveUI.Apply end.*/


        }
    });
    /*CherryGame.ResponsiveUI end.*/

    /*CherryGame.ResponsiveUI+RectEntry start.*/
    Bridge.define("CherryGame.ResponsiveUI.RectEntry", {
        $kind: 1002,
        fields: {
            target: null,
            apply: false,
            landscapeAnchor: null,
            landscapePos: null,
            landscapeSize: null,
            landscapeScale: 0,
            portraitAnchor: null,
            portraitPos: null,
            portraitSize: null,
            portraitScale: 0,
            keepScale: false
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI.RectEntry#init", this ); }

                this.landscapeAnchor = new UnityEngine.Vector2();
                this.landscapePos = new UnityEngine.Vector2();
                this.landscapeSize = new UnityEngine.Vector2();
                this.portraitAnchor = new UnityEngine.Vector2();
                this.portraitPos = new UnityEngine.Vector2();
                this.portraitSize = new UnityEngine.Vector2();
                this.apply = true;
                this.landscapeAnchor = new pc.Vec2( 0.5, 0.5 );
                this.landscapeScale = 1.0;
                this.portraitAnchor = new pc.Vec2( 0.5, 0.5 );
                this.portraitScale = 1.0;
            }
        }
    });
    /*CherryGame.ResponsiveUI+RectEntry end.*/

    /*CherryGame.ResponsiveUI+TextEntry start.*/
    Bridge.define("CherryGame.ResponsiveUI.TextEntry", {
        $kind: 1002,
        fields: {
            target: null,
            landscapeSize: 0,
            portraitSize: 0
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ResponsiveUI.TextEntry#init", this ); }

                this.landscapeSize = 40;
                this.portraitSize = 40;
            }
        }
    });
    /*CherryGame.ResponsiveUI+TextEntry end.*/

    /*CherryGame.TextOutline start.*/
    /**
     * Viền + bóng đổ cho Text bằng các bản sao đặt phía sau (không dùng Outline/Shadow mesh effect,
     vốn không hiển thị ổn định trên Luna). Tự đồng bộ chữ, cỡ, màu, alpha, vị trí với Text gốc.
     *
     * @public
     * @class CherryGame.TextOutline
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.TextOutline", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Ring: null
            },
            ctors: {
                init: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#init", this ); }

                    this.Ring = System.Array.init([
                        new pc.Vec2( 1, 0 ), 
                        new pc.Vec2( -1, 0 ), 
                        new pc.Vec2( 0, 1 ), 
                        new pc.Vec2( 0, -1 ), 
                        new pc.Vec2( 0.7071, 0.7071 ), 
                        new pc.Vec2( -0.7071, 0.7071 ), 
                        new pc.Vec2( 0.7071, -0.7071 ), 
                        new pc.Vec2( -0.7071, -0.7071 )
                    ], UnityEngine.Vector2);
                }
            }
        },
        fields: {
            outlineColor: null,
            thickness: 0,
            shadow: false,
            shadowColor: null,
            shadowDir: null,
            source: null,
            srcRt: null,
            copies: null,
            dirs: null,
            lastText: null,
            lastSize: 0,
            lastAlpha: 0
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#init", this ); }

                this.outlineColor = new UnityEngine.Color();
                this.shadowColor = new UnityEngine.Color();
                this.shadowDir = new UnityEngine.Vector2();
                this.outlineColor = new pc.Color( 0.0, 0.0, 0.0, 0.95 );
                this.thickness = 0.0;
                this.shadow = true;
                this.shadowColor = new pc.Color( 0.0, 0.0, 0.0, 0.6 );
                this.shadowDir = new pc.Vec2( 1.0, -1.6 );
                this.lastSize = -1;
                this.lastAlpha = -1.0;
            }
        },
        methods: {
            /*CherryGame.TextOutline.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#Awake", this ); }

                this.source = this.GetComponent(UnityEngine.UI.Text);
                this.srcRt = this.source.rectTransform;
                this.Build();
            },
            /*CherryGame.TextOutline.Awake end.*/

            /*CherryGame.TextOutline.Build start.*/
            Build: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#Build", this ); }

                var n = (CherryGame.TextOutline.Ring.length + (this.shadow ? 1 : 0)) | 0;
                this.copies = System.Array.init(n, null, UnityEngine.UI.Text);
                this.dirs = System.Array.init(n, function (){
                    return new UnityEngine.Vector2();
                }, UnityEngine.Vector2);
                var parent = this.srcRt.parent;
                var index = this.srcRt.GetSiblingIndex();
                for (var i = 0; i < n; i = (i + 1) | 0) {
                    var isShadow = this.shadow && i === 0;
                    var go = new UnityEngine.GameObject.$ctor3(isShadow ? (this.name || "") + "_Shadow" : (this.name || "") + "_Outline", UnityEngine.RectTransform);
                    var rt = Bridge.cast(go.transform, UnityEngine.RectTransform);
                    rt.SetParent(parent, false);
                    rt.SetSiblingIndex(((index + i) | 0)); // nằm trước (vẽ sau lưng) Text gốc
                    var t = go.AddComponent(UnityEngine.UI.Text);
                    t.raycastTarget = false;
                    t.color = isShadow ? this.shadowColor.$clone() : this.outlineColor.$clone();
                    this.copies[i] = t;
                    this.dirs[i] = isShadow ? this.shadowDir.$clone() : CherryGame.TextOutline.Ring[this.shadow ? ((i - 1) | 0) : i].$clone();
                }
                this.srcRt.SetSiblingIndex(((index + n) | 0));
                this.Sync(true);
            },
            /*CherryGame.TextOutline.Build end.*/

            /*CherryGame.TextOutline.OnEnable start.*/
            OnEnable: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#OnEnable", this ); }

                this.SetCopiesActive(true);
            },
            /*CherryGame.TextOutline.OnEnable end.*/

            /*CherryGame.TextOutline.OnDisable start.*/
            OnDisable: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#OnDisable", this ); }

                this.SetCopiesActive(false);
            },
            /*CherryGame.TextOutline.OnDisable end.*/

            /*CherryGame.TextOutline.SetCopiesActive start.*/
            SetCopiesActive: function (on) {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#SetCopiesActive", this ); }

                if (this.copies == null) {
                    return;
                }
                for (var i = 0; i < this.copies.length; i = (i + 1) | 0) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.copies[i], null)) {
                        this.copies[i].gameObject.SetActive(on);
                    }
                }
            },
            /*CherryGame.TextOutline.SetCopiesActive end.*/

            /*CherryGame.TextOutline.LateUpdate start.*/
            LateUpdate: function () {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#LateUpdate", this ); }

                this.Sync(false);
            },
            /*CherryGame.TextOutline.LateUpdate end.*/

            /*CherryGame.TextOutline.Sync start.*/
            Sync: function (force) {
if ( TRACE ) { TRACE( "CherryGame.TextOutline#Sync", this ); }

                if (this.copies == null || UnityEngine.MonoBehaviour.op_Equality(this.source, null)) {
                    return;
                }
                var alpha = this.source.color.a * this.source.canvasRenderer.GetAlpha();
                var textChanged = force || !Bridge.referenceEquals(this.source.text, this.lastText) || this.source.fontSize !== this.lastSize;
                var th = this.thickness > 0.0 ? this.thickness : UnityEngine.Mathf.Max(2.0, this.source.fontSize * 0.07);
                for (var i = 0; i < this.copies.length; i = (i + 1) | 0) {
                    var c = this.copies[i];
                    if (UnityEngine.MonoBehaviour.op_Equality(c, null)) {
                        continue;
                    }
                    if (textChanged) {
                        c.font = this.source.font;
                        c.text = this.source.text;
                        c.fontSize = this.source.fontSize;
                        c.fontStyle = this.source.fontStyle;
                        c.alignment = this.source.alignment;
                        c.horizontalOverflow = this.source.horizontalOverflow;
                        c.verticalOverflow = this.source.verticalOverflow;
                        c.supportRichText = false;
                    }
                    var rt = c.rectTransform;
                    rt.anchorMin = this.srcRt.anchorMin.$clone();
                    rt.anchorMax = this.srcRt.anchorMax.$clone();
                    rt.pivot = this.srcRt.pivot.$clone();
                    rt.sizeDelta = this.srcRt.sizeDelta.$clone();
                    rt.localScale = this.srcRt.localScale.$clone();
                    rt.localRotation = this.srcRt.localRotation.$clone();
                    var off = this.dirs[i].$clone().scale( th );
                    off.x *= this.srcRt.localScale.x;
                    off.y *= this.srcRt.localScale.y;
                    rt.anchoredPosition = this.srcRt.anchoredPosition.$clone().add( off );
                    if (force || !UnityEngine.Mathf.Approximately(alpha, this.lastAlpha)) {
                        c.canvasRenderer.SetAlpha(alpha);
                    }
                }
                this.lastText = this.source.text;
                this.lastSize = this.source.fontSize;
                this.lastAlpha = alpha;
            },
            /*CherryGame.TextOutline.Sync end.*/


        }
    });
    /*CherryGame.TextOutline end.*/

    /*CherryGame.Tutorial start.*/
    /**
     * Hướng dẫn bằng bàn tay:
      1) chạm ô đầu tiên để cầm khối -&gt; 2) bấm nút Đặt -&gt; 3) vuốt (hình ∞) để xoay góc nhìn -&gt; 4) kéo joystick để di chuyển.
     Người chơi vừa bắt đầu thao tác đúng là tắt bước đó và chuyển ngay sang bước tiếp theo.
     *
     * @public
     * @class CherryGame.Tutorial
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.Tutorial", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            tutorialEnabled: false,
            includeMoveStep: false,
            hintSelect: null,
            hintPlace: null,
            hintLook: null,
            hintMove: null,
            hand: null,
            handImage: null,
            hintLabel: null,
            group: null,
            hotbar: null,
            firstSlot: null,
            joystick: null,
            placeButton: null,
            cam: null,
            player: null,
            placer: null,
            infinity: null,
            infinityLabel: null,
            dim: null,
            highlightTarget: false,
            highlightSortingOrder: 0,
            dimDuringLook: false,
            handSortingOrder: 0,
            infinityCycle: 0,
            infinityScale: 0,
            joystickRadius: 0,
            tapRotation: 0,
            tapOffset: null,
            tapCycle: 0,
            lookStartPixels: 0,
            moveStartInput: 0,
            step: 0,
            paused: false,
            t: 0,
            fade: 0,
            dragStart: 0,
            placedStart: 0,
            joy: null,
            highlighted: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#init", this ); }

                this.tapOffset = new UnityEngine.Vector2();
                this.tutorialEnabled = true;
                this.includeMoveStep = false;
                this.hintSelect = "Tap to pick up a block";
                this.hintPlace = "Tap PLACE to build!";
                this.hintLook = "SWIPE TO MOVE";
                this.hintMove = "Use the joystick to walk";
                this.highlightTarget = true;
                this.highlightSortingOrder = 32;
                this.dimDuringLook = true;
                this.handSortingOrder = 100;
                this.infinityCycle = 2.4;
                this.infinityScale = 0.92;
                this.joystickRadius = 0.28;
                this.tapRotation = 160.0;
                this.tapOffset = new pc.Vec2( 8.0, 30.0 );
                this.tapCycle = 1.1;
                this.lookStartPixels = 12.0;
                this.moveStartInput = 0.2;
                this.step = CherryGame.Tutorial.Step.Idle;
            }
        },
        methods: {
            /*CherryGame.Tutorial.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#Start", this ); }

                if (UnityEngine.MonoBehaviour.op_Inequality(this.group, null)) {
                    this.group.alpha = 0.0;
                }
                if (UnityEngine.Component.op_Inequality(this.hand, null)) {
                    this.hand.gameObject.SetActive(false);
                }
                if (UnityEngine.Component.op_Inequality(this.infinity, null)) {
                    this.infinity.gameObject.SetActive(false);
                }
                if (UnityEngine.Component.op_Inequality(this.joystick, null)) {
                    this.joy = this.joystick.GetComponent(CherryGame.VirtualJoystick);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.infinityLabel, null)) {
                    this.infinityLabel.text = this.hintLook;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                    this.dim.gameObject.SetActive(false);
                }
                // bàn tay luôn nằm trên cùng
                if (UnityEngine.Component.op_Inequality(this.hand, null)) {
                    this.hand.SetAsLastSibling();
                    var hc = this.hand.GetComponent(UnityEngine.Canvas);
                    if (UnityEngine.Component.op_Equality(hc, null)) {
                        hc = this.hand.gameObject.AddComponent(UnityEngine.Canvas);
                    }
                    hc.overrideSorting = true;
                    hc.sortingOrder = UnityEngine.Mathf.Max(this.handSortingOrder, ((this.highlightSortingOrder + 1) | 0));
                }
            },
            /*CherryGame.Tutorial.Start end.*/

            /*CherryGame.Tutorial.Begin start.*/
            Begin: function () {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#Begin", this ); }

                if (!this.tutorialEnabled) {
                    this.GoTo(CherryGame.Tutorial.Step.Done);
                    return;
                }
                this.GoTo(CherryGame.Tutorial.Step.Select);
            },
            /*CherryGame.Tutorial.Begin end.*/

            /*CherryGame.Tutorial.SetPaused start.*/
            SetPaused: function (p) {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#SetPaused", this ); }

                this.paused = p;
            },
            /*CherryGame.Tutorial.SetPaused end.*/

            /*CherryGame.Tutorial.GoTo start.*/
            GoTo: function (s) {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#GoTo", this ); }

                this.step = s;
                this.t = 0.0;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.cam, null)) {
                    this.dragStart = this.cam.DragAccum;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.placer, null)) {
                    this.placedStart = this.placer.PlacedCount;
                }
                var look = s === CherryGame.Tutorial.Step.Look;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.hintLabel, null)) {
                    this.hintLabel.text = s === CherryGame.Tutorial.Step.Select ? this.hintSelect : s === CherryGame.Tutorial.Step.Place ? this.hintPlace : s === CherryGame.Tutorial.Step.Move ? this.hintMove : "";
                    this.hintLabel.gameObject.SetActive(!look);
                }
                if (UnityEngine.Component.op_Inequality(this.infinity, null)) {
                    this.infinity.gameObject.SetActive(look);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.infinityLabel, null)) {
                    this.infinityLabel.text = this.hintLook;
                }
                if (UnityEngine.Component.op_Inequality(this.hand, null)) {
                    this.hand.gameObject.SetActive(s !== CherryGame.Tutorial.Step.Done && s !== CherryGame.Tutorial.Step.Idle);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.dim, null)) {
                    this.dim.gameObject.SetActive(s !== CherryGame.Tutorial.Step.Done && s !== CherryGame.Tutorial.Step.Idle && (this.dimDuringLook || !look));
                }
                this.Highlight(s === CherryGame.Tutorial.Step.Select ? this.firstSlot : s === CherryGame.Tutorial.Step.Place ? this.placeButton : s === CherryGame.Tutorial.Step.Move ? this.joystick : null);
            },
            /*CherryGame.Tutorial.GoTo end.*/

            /*CherryGame.Tutorial.Highlight start.*/
            Highlight: function (target) {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#Highlight", this ); }

                if (UnityEngine.Component.op_Inequality(this.highlighted, null)) {
                    this.highlighted.overrideSorting = false;
                    this.highlighted = null;
                }
                if (!this.highlightTarget || UnityEngine.Component.op_Equality(target, null)) {
                    return;
                }
                var c = target.GetComponent(UnityEngine.Canvas);
                if (UnityEngine.Component.op_Equality(c, null)) {
                    c = target.gameObject.AddComponent(UnityEngine.Canvas);
                    if (UnityEngine.MonoBehaviour.op_Equality(target.GetComponent(UnityEngine.UI.GraphicRaycaster), null)) {
                        target.gameObject.AddComponent(UnityEngine.UI.GraphicRaycaster);
                    }
                }
                c.overrideSorting = true;
                c.sortingOrder = this.highlightSortingOrder;
                this.highlighted = c;
            },
            /*CherryGame.Tutorial.Highlight end.*/

            /*CherryGame.Tutorial.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#Update", this ); }

                var dt = UnityEngine.Time.unscaledDeltaTime;
                var visible = this.step !== CherryGame.Tutorial.Step.Idle && this.step !== CherryGame.Tutorial.Step.Done && !this.paused;
                this.fade = UnityEngine.Mathf.MoveTowards(this.fade, visible ? 1.0 : 0.0, dt * 5.0);
                if (UnityEngine.MonoBehaviour.op_Inequality(this.group, null)) {
                    this.group.alpha = this.fade;
                }
                if (this.step === CherryGame.Tutorial.Step.Idle || this.step === CherryGame.Tutorial.Step.Done || this.paused) {
                    return;
                }

                // vừa bắt đầu thao tác đúng -> sang bước tiếp ngay
                var started = false;
                if (this.step === CherryGame.Tutorial.Step.Select) {
                    started = UnityEngine.MonoBehaviour.op_Inequality(this.hotbar, null) && this.hotbar.SelectedItem != null;
                } else {
                    if (this.step === CherryGame.Tutorial.Step.Place) {
                        started = UnityEngine.MonoBehaviour.op_Inequality(this.placer, null) && this.placer.PlacedCount > this.placedStart;
                    } else {
                        if (this.step === CherryGame.Tutorial.Step.Look) {
                            started = UnityEngine.MonoBehaviour.op_Inequality(this.cam, null) && this.cam.DragAccum - this.dragStart > this.lookStartPixels;
                        } else {
                            if (this.step === CherryGame.Tutorial.Step.Move) {
                                started = UnityEngine.MonoBehaviour.op_Inequality(this.joy, null) && (this.joy.IsPressed || this.joy.Value.length() > this.moveStartInput);
                            }
                        }
                    }
                }
                if (started) {
                    var next = (this.step + 1) | 0;
                    if (next === CherryGame.Tutorial.Step.Move && !this.includeMoveStep) {
                        next = CherryGame.Tutorial.Step.Done;
                    }
                    this.GoTo(next);
                    return;
                }

                this.t += dt;
                this.AnimateHand();
            },
            /*CherryGame.Tutorial.Update end.*/

            /*CherryGame.Tutorial.AnimateHand start.*/
            AnimateHand: function () {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#AnimateHand", this ); }

                if (UnityEngine.Component.op_Equality(this.hand, null)) {
                    return;
                }
                var press = { };
                if (this.step === CherryGame.Tutorial.Step.Select) {
                    this.TapAt(this.firstSlot, press);
                } else {
                    if (this.step === CherryGame.Tutorial.Step.Place) {
                        this.TapAt(this.placeButton, press);
                    } else {
                        if (this.step === CherryGame.Tutorial.Step.Look) {
                            // bàn tay chạy theo hình ∞ (lemniscate)
                            this.hand.localRotation = pc.Quat.IDENTITY.clone();
                            var c = UnityEngine.Component.op_Inequality(this.infinity, null) ? this.infinity.position.$clone() : new pc.Vec3( UnityEngine.Screen.width * 0.5, UnityEngine.Screen.height * 0.5, 0.0 );
                            var a = UnityEngine.Component.op_Inequality(this.infinity, null) ? this.infinity.rect.width * 0.5 * this.infinity.lossyScale.x * this.infinityScale : 200.0;
                            var th = (this.t / UnityEngine.Mathf.Max(0.2, this.infinityCycle)) * UnityEngine.Mathf.PI * 2.0;
                            var sn = Math.sin(th), cs = Math.cos(th), d = 1.0 + sn * sn;
                            this.hand.position = c.$clone().add( new pc.Vec3( a * cs / d, a * sn * cs / d * 1.1, 0.0 ) );
                            press.v = 1.0;
                            this.SetHandAlpha(1.0);
                        } else {
                            this.hand.localRotation = pc.Quat.IDENTITY.clone();
                            var c1 = UnityEngine.Component.op_Inequality(this.joystick, null) ? this.joystick.position.$clone() : new pc.Vec3( UnityEngine.Screen.width * 0.15, UnityEngine.Screen.height * 0.2, 0.0 );
                            var r = UnityEngine.Component.op_Inequality(this.joystick, null) ? this.joystick.rect.width * this.joystick.lossyScale.x * this.joystickRadius : 60.0;
                            var ang = this.t * 2.4;
                            this.hand.position = c1.$clone().add( new pc.Vec3( Math.sin(ang) * r * 0.6, Math.abs(Math.cos(ang * 0.5)) * r, 0.0 ) );
                            press.v = 1.0;
                            this.SetHandAlpha(1.0);
                        }
                    }
                }
                var s = 1.0 - press.v * 0.12;
                this.hand.localScale = new pc.Vec3( s, s, 1.0 );
            },
            /*CherryGame.Tutorial.AnimateHand end.*/

            /*CherryGame.Tutorial.TapAt start.*/
            TapAt: function (target, press) {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#TapAt", this ); }

                press.v = 0.0;
                if (UnityEngine.Component.op_Equality(target, null)) {
                    return;
                }
                var cycle = UnityEngine.Mathf.Max(0.2, this.tapCycle), k = (this.t % cycle) / cycle;
                press.v = Math.max(0, Math.min(1, 1.0 - Math.abs(k - 0.45) / 0.15));
                // tay úp xuống từ phía trên (hotbar / nút đặt nằm sát mép dưới màn hình)
                this.hand.localRotation = new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, this.tapRotation );
                var offset = new pc.Vec3( this.tapOffset.x, this.tapOffset.y, 0.0 ).clone().scale( (1.0 - press.v) ).clone().scale( this.hand.lossyScale.y );
                this.hand.position = target.position.$clone().add( offset );
                this.SetHandAlpha(1.0);
            },
            /*CherryGame.Tutorial.TapAt end.*/

            /*CherryGame.Tutorial.SetHandAlpha start.*/
            SetHandAlpha: function (a) {
if ( TRACE ) { TRACE( "CherryGame.Tutorial#SetHandAlpha", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(this.handImage, null)) {
                    return;
                }
                var c = this.handImage.color.$clone();
                c.a = a;
                this.handImage.color = c.$clone();
            },
            /*CherryGame.Tutorial.SetHandAlpha end.*/


        }
    });
    /*CherryGame.Tutorial end.*/

    /*CherryGame.Tutorial+Step start.*/
    Bridge.define("CherryGame.Tutorial.Step", {
        $kind: 1006,
        statics: {
            fields: {
                Idle: 0,
                Select: 1,
                Place: 2,
                Look: 3,
                Move: 4,
                Done: 5
            }
        }
    });
    /*CherryGame.Tutorial+Step end.*/

    /*CherryGame.ThirdPersonCamera start.*/
    /**
     * Camera góc nhìn thứ 3 sau lưng. Vuốt màn hình / kéo chuột (ngoài UI) để xoay; tự quay về sau lưng khi di chuyển.
     Chống xuyên địa hình bằng heightmap voxel (không dùng Physics – tương thích Luna).
     *
     * @public
     * @class CherryGame.ThirdPersonCamera
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.ThirdPersonCamera", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            target: null,
            world: null,
            pivotOffset: null,
            shoulderOffset: 0,
            distance: 0,
            portraitDistanceMul: 0,
            landscapeFov: 0,
            portraitFov: 0,
            portraitShoulderMul: 0,
            camComp: null,
            minDistance: 0,
            pitch: 0,
            minPitch: 0,
            maxPitch: 0,
            dragSensitivity: 0,
            autoFollow: 0,
            autoFollowDelay: 0,
            groundClearance: 0,
            collisionSteps: 0,
            /**
             * Tổng quãng kéo xoay camera (px) – dùng cho tutorial.
             *
             * @instance
             * @public
             * @memberof CherryGame.ThirdPersonCamera
             * @function DragAccum
             * @type number
             */
            DragAccum: 0,
            inputEnabled: false,
            yaw: 0,
            currentDistance: 0,
            lastDragTime: 0,
            dragFinger: 0,
            mouseDrag: false,
            lastPos: null,
            lastTargetPos: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonCamera#init", this ); }

                this.pivotOffset = new UnityEngine.Vector3();
                this.lastPos = new UnityEngine.Vector2();
                this.lastTargetPos = new UnityEngine.Vector3();
                this.pivotOffset = new pc.Vec3( 0.0, 1.55, 0.0 );
                this.shoulderOffset = 0.85;
                this.distance = 4.5;
                this.portraitDistanceMul = 1.3;
                this.landscapeFov = 70.0;
                this.portraitFov = 82.0;
                this.portraitShoulderMul = 0.6;
                this.minDistance = 0.8;
                this.pitch = 18.0;
                this.minPitch = -10.0;
                this.maxPitch = 65.0;
                this.dragSensitivity = 0.18;
                this.autoFollow = 2.5;
                this.autoFollowDelay = 1.2;
                this.groundClearance = 0.35;
                this.collisionSteps = 12;
                this.inputEnabled = true;
                this.lastDragTime = -99.0;
                this.dragFinger = -1;
            }
        },
        methods: {
            /*CherryGame.ThirdPersonCamera.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonCamera#Start", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(this.world, null)) {
                    this.world = CherryGame.VoxelWorld.Instance;
                }
                if (UnityEngine.Component.op_Inequality(this.target, null)) {
                    this.yaw = this.target.eulerAngles.y;
                    this.lastTargetPos = this.target.position.$clone();
                }
                this.currentDistance = this.distance;
            },
            /*CherryGame.ThirdPersonCamera.Start end.*/

            /*CherryGame.ThirdPersonCamera.LateUpdate start.*/
            LateUpdate: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonCamera#LateUpdate", this ); }

                if (UnityEngine.Component.op_Equality(this.target, null)) {
                    return;
                }
                var dt = UnityEngine.Time.deltaTime;
                this.HandleDrag();

                var tp = this.target.position.$clone();
                var moving = (tp.$clone().sub( this.lastTargetPos )).lengthSq() > 1E-05;
                this.lastTargetPos = tp.$clone();
                if (moving && UnityEngine.Time.time - this.lastDragTime > this.autoFollowDelay) {
                    // chỉ bám theo khi nhân vật quay lưng về camera; đi lùi / đi ngang không xoay camera (tránh quay vòng)
                    var delta = UnityEngine.Mathf.DeltaAngle(this.yaw, this.target.eulerAngles.y);
                    var w = Math.cos(delta * UnityEngine.Mathf.Deg2Rad);
                    if (w > 0.25) {
                        this.yaw += delta * (1.0 - UnityEngine.Mathf.Exp(-this.autoFollow * w * dt));
                    }
                }

                this.pitch = Math.max(this.minPitch, Math.min(this.pitch, this.maxPitch));
                var portrait = UnityEngine.Screen.height > UnityEngine.Screen.width;
                if (UnityEngine.Component.op_Equality(this.camComp, null)) {
                    this.camComp = this.GetComponent(UnityEngine.Camera);
                }
                if (UnityEngine.Component.op_Inequality(this.camComp, null)) {
                    this.camComp.fieldOfView = portrait ? this.portraitFov : this.landscapeFov;
                }
                var distance = this.distance * (portrait ? this.portraitDistanceMul : 1.0);
                var shoulderOffset = this.shoulderOffset * (portrait ? this.portraitShoulderMul : 1.0);
                var rot = new pc.Quat().setFromEulerAngles_Unity( this.pitch, this.yaw, 0.0 );
                var pivot = tp.$clone().add( this.pivotOffset ).add( (rot.transformVector( pc.Vec3.RIGHT.clone() )).clone().scale( shoulderOffset ) );
                var dir = rot.transformVector( new pc.Vec3( 0, 0, -1 ) );

                var want = distance;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.world, null) && this.collisionSteps > 0) {
                    var step = distance / this.collisionSteps;
                    for (var i = 1; i <= this.collisionSteps; i = (i + 1) | 0) {
                        var d = step * i;
                        var p = pivot.$clone().add( dir.$clone().clone().scale( d ) );
                        if (p.y < this.world.SurfaceAt(p.x, p.z) + this.groundClearance || this.world.IsSolid(Math.floor(p.x), Math.floor(p.y), Math.floor(p.z))) {
                            want = UnityEngine.Mathf.Max(this.minDistance, d - step);
                            break;
                        }
                    }
                }
                this.currentDistance = want < this.currentDistance ? want : pc.math.lerp(this.currentDistance, want, 1.0 - UnityEngine.Mathf.Exp(-6.0 * dt));

                this.transform.position = pivot.$clone().add( dir.$clone().clone().scale( this.currentDistance ) );
                this.transform.rotation = rot.$clone();
            },
            /*CherryGame.ThirdPersonCamera.LateUpdate end.*/

            /*CherryGame.ThirdPersonCamera.HandleDrag start.*/
            HandleDrag: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonCamera#HandleDrag", this ); }

                var es = UnityEngine.EventSystems.EventSystem.current;
                var delta = pc.Vec2.ZERO.clone();
                var touchCount = UnityEngine.Input.touchCount;
                if (touchCount > 0) {
                    for (var i = 0; i < touchCount; i = (i + 1) | 0) {
                        var t = UnityEngine.Input.GetTouch(i);
                        if (t.phase === UnityEngine.TouchPhase.Began) {
                            if (this.dragFinger < 0 && (UnityEngine.MonoBehaviour.op_Equality(es, null) || !es.IsPointerOverGameObject$1(t.fingerId))) {
                                this.dragFinger = t.fingerId;
                                this.lastPos = t.position.$clone();
                            }
                        } else if (t.fingerId === this.dragFinger) {
                            if (t.phase === UnityEngine.TouchPhase.Ended || t.phase === UnityEngine.TouchPhase.Canceled) {
                                this.dragFinger = -1;
                            } else {
                                delta = t.position.$clone().sub( this.lastPos );
                                this.lastPos = t.position.$clone();
                            }
                        }
                    }
                } else {
                    this.dragFinger = -1;
                    var mp = UnityEngine.Vector2.FromVector3(UnityEngine.Input.mousePosition.$clone());
                    if (UnityEngine.Input.GetMouseButtonDown(0) && (UnityEngine.MonoBehaviour.op_Equality(es, null) || !es.IsPointerOverGameObject())) {
                        this.mouseDrag = true;
                        this.lastPos = mp.$clone();
                    }
                    if (UnityEngine.Input.GetMouseButtonUp(0)) {
                        this.mouseDrag = false;
                    }
                    if (this.mouseDrag) {
                        delta = mp.$clone().sub( this.lastPos );
                        this.lastPos = mp.$clone();
                    }
                }

                if (!this.inputEnabled) {
                    delta = pc.Vec2.ZERO.clone();
                }
                if (delta.x !== 0.0 || delta.y !== 0.0) {
                    this.DragAccum += delta.length();
                    this.yaw += delta.x * this.dragSensitivity;
                    this.pitch -= delta.y * this.dragSensitivity;
                    this.lastDragTime = UnityEngine.Time.time;
                }
            },
            /*CherryGame.ThirdPersonCamera.HandleDrag end.*/


        }
    });
    /*CherryGame.ThirdPersonCamera end.*/

    /*CherryGame.ThirdPersonController start.*/
    /**
     * Di chuyển nhân vật bằng Transform trên VoxelWorld (không dùng CharacterController/Physics – tương thích Luna).
     Tự bước lên bậc 1 block (kể cả khối người chơi đặt), trượt dọc tường, rơi theo trọng lực.
     *
     * @public
     * @class CherryGame.ThirdPersonController
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.ThirdPersonController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            cameraTransform: null,
            joystick: null,
            character: null,
            world: null,
            moveSpeed: 0,
            turnSpeed: 0,
            gravity: 0,
            radius: 0,
            bodyHeight: 0,
            stepHeight: 0,
            stepUpSpeed: 0,
            fallRespawnY: 0,
            verticalVelocity: 0,
            spawnPos: null,
            spawnRot: null,
            inputEnabled: false
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#init", this ); }

                this.spawnPos = new UnityEngine.Vector3();
                this.spawnRot = new UnityEngine.Quaternion();
                this.moveSpeed = 4.3;
                this.turnSpeed = 720.0;
                this.gravity = -28.0;
                this.radius = 0.28;
                this.bodyHeight = 1.8;
                this.stepHeight = 1.05;
                this.stepUpSpeed = 9.0;
                this.fallRespawnY = -10.0;
                this.inputEnabled = true;
            }
        },
        methods: {
            /*CherryGame.ThirdPersonController.SetInputEnabled start.*/
            SetInputEnabled: function (on) {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#SetInputEnabled", this ); }

                this.inputEnabled = on;
            },
            /*CherryGame.ThirdPersonController.SetInputEnabled end.*/

            /*CherryGame.ThirdPersonController.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#Awake", this ); }

                this.spawnPos = this.transform.position.$clone();
                this.spawnRot = this.transform.rotation.$clone();
            },
            /*CherryGame.ThirdPersonController.Awake end.*/

            /*CherryGame.ThirdPersonController.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#Start", this ); }

                if (UnityEngine.Component.op_Equality(this.cameraTransform, null) && UnityEngine.Component.op_Inequality(UnityEngine.Camera.main, null)) {
                    this.cameraTransform = UnityEngine.Camera.main.transform;
                }
                if (UnityEngine.MonoBehaviour.op_Equality(this.world, null)) {
                    this.world = CherryGame.VoxelWorld.Instance;
                }
            },
            /*CherryGame.ThirdPersonController.Start end.*/

            /*CherryGame.ThirdPersonController.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#Update", this ); }

                var dt = UnityEngine.Time.deltaTime;
                var input = UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null) ? this.joystick.Value.$clone() : pc.Vec2.ZERO.clone();
                if (!this.inputEnabled) {
                    input = pc.Vec2.ZERO.clone();
                }
                if (input.lengthSq() > 1.0) {
                    input.normalize();
                }

                var fwd = new pc.Vec3( 0, 0, 1 ), right = pc.Vec3.RIGHT.clone();
                if (UnityEngine.Component.op_Inequality(this.cameraTransform, null)) {
                    fwd = this.cameraTransform.forward.$clone();
                    fwd.y = 0.0;
                    fwd.normalize();
                    right = this.cameraTransform.right.$clone();
                    right.y = 0.0;
                    right.normalize();
                }
                var move = fwd.$clone().clone().scale( input.y ).add( right.$clone().clone().scale( input.x ) );
                var moveAmount = move.length();

                // nhân vật quay mặt theo hướng di chuyển (kể cả khi kéo xuống: quay người đi về phía camera);
                // camera không bám theo khi nhân vật quay mặt về camera nên không bị quay vòng
                if (moveAmount > 0.01) {
                    var target = new pc.Quat().lookRotation( move.$clone().scale( 1.0 / ( moveAmount ) ), pc.Vec3.UP.clone() );
                    this.transform.rotation = pc.Quat.rotateTowards( this.transform.rotation.$clone(), target.$clone(), this.turnSpeed * dt );
                }

                var pos = this.transform.position.$clone();
                if (UnityEngine.MonoBehaviour.op_Inequality(this.world, null)) {
                    var delta = move.$clone().clone().scale( (this.moveSpeed * dt) );
                    if (delta.x !== 0.0) {
                        var t = new pc.Vec3( pos.x + delta.x, pos.y, pos.z );
                        if (this.world.MaxSupport(t, this.radius, this.stepHeight, this.bodyHeight) - pos.y <= this.stepHeight) {
                            pos.x = t.x;
                        }
                    }
                    if (delta.z !== 0.0) {
                        var t1 = new pc.Vec3( pos.x, pos.y, pos.z + delta.z );
                        if (this.world.MaxSupport(t1, this.radius, this.stepHeight, this.bodyHeight) - pos.y <= this.stepHeight) {
                            pos.z = t1.z;
                        }
                    }

                    var ground = this.world.MaxSupport(pos, this.radius, this.stepHeight, this.bodyHeight);
                    if (ground >= CherryGame.VoxelWorld.OutsideHeight) {
                        ground = pos.y;
                    }
                    if (pos.y > ground + 0.001) {
                        this.verticalVelocity += this.gravity * dt;
                        pos.y += this.verticalVelocity * dt;
                        if (pos.y <= ground) {
                            pos.y = ground;
                            this.verticalVelocity = 0.0;
                        }
                    } else {
                        this.verticalVelocity = 0.0;
                        pos.y = UnityEngine.Mathf.MoveTowards(pos.y, ground, this.stepUpSpeed * dt);
                    }
                } else {
                    pos = pos.$clone().add( move.$clone().clone().scale( (this.moveSpeed * dt) ) );
                }
                this.transform.position = pos.$clone();

                if (UnityEngine.MonoBehaviour.op_Inequality(this.character, null)) {
                    this.character.SetMoveSpeed(moveAmount);
                }
                if (pos.y < this.fallRespawnY) {
                    this.Respawn();
                }
            },
            /*CherryGame.ThirdPersonController.Update end.*/

            /*CherryGame.ThirdPersonController.Respawn start.*/
            Respawn: function () {
if ( TRACE ) { TRACE( "CherryGame.ThirdPersonController#Respawn", this ); }

                this.transform.position = this.spawnPos.$clone();
                this.transform.rotation = this.spawnRot.$clone();
                this.verticalVelocity = 0.0;
            },
            /*CherryGame.ThirdPersonController.Respawn end.*/


        }
    });
    /*CherryGame.ThirdPersonController end.*/

    /*CherryGame.VirtualJoystick start.*/
    /**
     * Nút di chuyển dạng joystick ảo (chuột hoặc cảm ứng).
     *
     * @public
     * @class CherryGame.VirtualJoystick
     * @augments UnityEngine.MonoBehaviour
     * @implements  UnityEngine.EventSystems.IPointerDownHandler
     * @implements  UnityEngine.EventSystems.IDragHandler
     * @implements  UnityEngine.EventSystems.IPointerUpHandler
     */
    Bridge.define("CherryGame.VirtualJoystick", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IDragHandler,UnityEngine.EventSystems.IPointerUpHandler],
        fields: {
            background: null,
            knob: null,
            deadZone: 0,
            Value: null,
            IsPressed: false
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnDrag", "UnityEngine$EventSystems$IDragHandler$OnDrag",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#init", this ); }

                this.Value = new UnityEngine.Vector2();
                this.deadZone = 0.12;
            }
        },
        methods: {
            /*CherryGame.VirtualJoystick.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#Awake", this ); }

                if (UnityEngine.Component.op_Equality(this.background, null)) {
                    this.background = Bridge.cast(this.transform, UnityEngine.RectTransform);
                }
            },
            /*CherryGame.VirtualJoystick.Awake end.*/

            /*CherryGame.VirtualJoystick.OnPointerDown start.*/
            OnPointerDown: function (e) {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#OnPointerDown", this ); }

                this.IsPressed = true;
                this.OnDrag(e);
            },
            /*CherryGame.VirtualJoystick.OnPointerDown end.*/

            /*CherryGame.VirtualJoystick.OnDrag start.*/
            OnDrag: function (e) {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#OnDrag", this ); }

                var local = { v : new UnityEngine.Vector2() };
                if (!UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(this.background, e.position, e.pressEventCamera, local)) {
                    return;
                }
                var radius = this.background.rect.width * 0.5;
                var v = pc.Vec2.lengthClamp( (local.v.$clone().sub( this.background.rect.center )).scale( 1.0 / ( radius ) ), 1.0 );
                if (UnityEngine.Object.op_Implicit(this.knob)) {
                    this.knob.anchoredPosition = v.$clone().scale( radius );
                }
                this.Value = v.length() < this.deadZone ? pc.Vec2.ZERO.clone() : v.$clone();
            },
            /*CherryGame.VirtualJoystick.OnDrag end.*/

            /*CherryGame.VirtualJoystick.OnPointerUp start.*/
            OnPointerUp: function (e) {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#OnPointerUp", this ); }

                this.IsPressed = false;
                this.Value = pc.Vec2.ZERO.clone();
                if (UnityEngine.Object.op_Implicit(this.knob)) {
                    this.knob.anchoredPosition = pc.Vec2.ZERO.clone();
                }
            },
            /*CherryGame.VirtualJoystick.OnPointerUp end.*/

            /*CherryGame.VirtualJoystick.OnDisable start.*/
            OnDisable: function () {
if ( TRACE ) { TRACE( "CherryGame.VirtualJoystick#OnDisable", this ); }

                this.IsPressed = false;
                this.Value = pc.Vec2.ZERO.clone();
                if (UnityEngine.Object.op_Implicit(this.knob)) {
                    this.knob.anchoredPosition = pc.Vec2.ZERO.clone();
                }
            },
            /*CherryGame.VirtualJoystick.OnDisable end.*/


        }
    });
    /*CherryGame.VirtualJoystick end.*/

    /*CherryGame.VoxelWorld start.*/
    /**
     * Thế giới voxel nhẹ cho Luna: heightmap bake sẵn + khối cây tĩnh + khối người chơi đặt.
     Thay cho Physics/MeshCollider/CharacterController.
     *
     * @public
     * @class CherryGame.VoxelWorld
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CherryGame.VoxelWorld", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                OutsideHeight: 0,
                Instance: null
            },
            ctors: {
                init: function () {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#init", this ); }

                    this.OutsideHeight = 9999.0;
                }
            },
            methods: {
                /*CherryGame.VoxelWorld.Key:static start.*/
                Key: function (x, y, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#Key", this ); }

                    if (y < 0) {
                        y = 0;
                    } else {
                        if (y > 255) {
                            y = 255;
                        }
                    }
                    return ((Bridge.Int.mul((((Bridge.Int.mul((((x + 512) | 0)), 1024) + (((z + 512) | 0))) | 0)), 256) + y) | 0);
                },
                /*CherryGame.VoxelWorld.Key:static end.*/


            }
        },
        fields: {
            originX: 0,
            originZ: 0,
            sizeX: 0,
            sizeZ: 0,
            heights: null,
            blocked: null,
            staticSolids: null,
            solidSet: null,
            placed: null
        },
        props: {
            PlacedCount: {
                get: function () {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#PlacedCount#get", this ); }

                    return this.placed == null ? 0 : this.placed.Count;
                }
            }
        },
        methods: {
            /*CherryGame.VoxelWorld.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#Awake", this ); }

                CherryGame.VoxelWorld.Instance = this;
                this.EnsureInit();
            },
            /*CherryGame.VoxelWorld.Awake end.*/

            /*CherryGame.VoxelWorld.OnDestroy start.*/
            OnDestroy: function () {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#OnDestroy", this ); }

                if (UnityEngine.MonoBehaviour.op_Equality(CherryGame.VoxelWorld.Instance, this)) {
                    CherryGame.VoxelWorld.Instance = null;
                }
            },
            /*CherryGame.VoxelWorld.OnDestroy end.*/

            /*CherryGame.VoxelWorld.EnsureInit start.*/
            EnsureInit: function () {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#EnsureInit", this ); }

                if (this.solidSet != null) {
                    return;
                }
                this.solidSet = new (System.Collections.Generic.HashSet$1(System.Int32)).ctor();
                if (this.staticSolids != null) {
                    for (var i = 0; i < this.staticSolids.length; i = (i + 1) | 0) {
                        this.solidSet.add(this.staticSolids[i]);
                    }
                }
                this.placed = new (System.Collections.Generic.Dictionary$2(System.Int32,System.Single)).ctor();
            },
            /*CherryGame.VoxelWorld.EnsureInit end.*/

            /*CherryGame.VoxelWorld.Index start.*/
            Index: function (x, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#Index", this ); }

                var ix = (x - this.originX) | 0, iz = (z - this.originZ) | 0;
                if (ix < 0 || iz < 0 || ix >= this.sizeX || iz >= this.sizeZ) {
                    return -1;
                }
                return ((ix + Bridge.Int.mul(iz, this.sizeX)) | 0);
            },
            /*CherryGame.VoxelWorld.Index end.*/

            /*CherryGame.VoxelWorld.InBounds start.*/
            InBounds: function (x, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#InBounds", this ); }

                return this.Index(x, z) >= 0;
            },
            /*CherryGame.VoxelWorld.InBounds end.*/

            /*CherryGame.VoxelWorld.SurfaceAt start.*/
            /**
             * Độ cao bề mặt tại (x,z) – dùng cho camera (nước tính theo mặt nước).
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {number}    x    
             * @param   {number}    z
             * @return  {number}
             */
            SurfaceAt: function (x, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#SurfaceAt", this ); }

                var i = this.Index(Math.floor(x), Math.floor(z));
                return i < 0 ? -9999.0 : this.heights[i] * 0.5;
            },
            /*CherryGame.VoxelWorld.SurfaceAt end.*/

            /*CherryGame.VoxelWorld.WalkableAt start.*/
            /**
             * Độ cao mặt đất gốc có thể đứng tại (x,z); OutsideHeight nếu bị chặn.
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {number}    x    
             * @param   {number}    z
             * @return  {number}
             */
            WalkableAt: function (x, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#WalkableAt", this ); }

                var i = this.Index(Math.floor(x), Math.floor(z));
                if (i < 0 || this.blocked[i] !== 0) {
                    return CherryGame.VoxelWorld.OutsideHeight;
                }
                return this.heights[i] * 0.5;
            },
            /*CherryGame.VoxelWorld.WalkableAt end.*/

            /*CherryGame.VoxelWorld.MaxWalkable start.*/
            MaxWalkable: function (p, r) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#MaxWalkable", this ); }

                var a = this.WalkableAt(p.x - r, p.z - r), b = this.WalkableAt(p.x + r, p.z - r);
                var c = this.WalkableAt(p.x - r, p.z + r), d = this.WalkableAt(p.x + r, p.z + r);
                return UnityEngine.Mathf.Max(UnityEngine.Mathf.Max(a, b), UnityEngine.Mathf.Max(c, d));
            },
            /*CherryGame.VoxelWorld.MaxWalkable end.*/

            /*CherryGame.VoxelWorld.ColumnSupport start.*/
            /**
             * Mặt đỡ cao nhất trong cột (kể cả khối đã đặt) mà chân có thể bước lên; OutsideHeight nếu có tường chắn.
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {number}    x        
             * @param   {number}    z        
             * @param   {number}    feetY    
             * @param   {number}    step     
             * @param   {number}    body
             * @return  {number}
             */
            ColumnSupport: function (x, z, feetY, step, body) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#ColumnSupport", this ); }

                this.EnsureInit();
                var cx = Math.floor(x), cz = Math.floor(z);
                var i = this.Index(cx, cz);
                if (i < 0 || this.blocked[i] !== 0) {
                    return CherryGame.VoxelWorld.OutsideHeight;
                }
                var top = this.heights[i] * 0.5;
                if (this.placed.Count === 0) {
                    return top;
                }
                var y0 = UnityEngine.Mathf.Max(0, Math.floor(top));
                var y1 = Math.floor(feetY + body);
                for (var y = y0; y <= y1; y = (y + 1) | 0) {
                    var h = { };
                    if (!this.placed.tryGetValue(CherryGame.VoxelWorld.Key(cx, y, cz), h)) {
                        continue;
                    }
                    var t = h.v;
                    if (t <= feetY + step) {
                        if (t > top) {
                            top = t;
                        }
                    } else if (y < feetY + body) {
                        return CherryGame.VoxelWorld.OutsideHeight;
                    }
                }
                return top;
            },
            /*CherryGame.VoxelWorld.ColumnSupport end.*/

            /*CherryGame.VoxelWorld.MaxSupport start.*/
            MaxSupport: function (p, r, step, body) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#MaxSupport", this ); }

                var a = this.ColumnSupport(p.x - r, p.z - r, p.y, step, body);
                var b = this.ColumnSupport(p.x + r, p.z - r, p.y, step, body);
                var c = this.ColumnSupport(p.x - r, p.z + r, p.y, step, body);
                var d = this.ColumnSupport(p.x + r, p.z + r, p.y, step, body);
                return UnityEngine.Mathf.Max(UnityEngine.Mathf.Max(a, b), UnityEngine.Mathf.Max(c, d));
            },
            /*CherryGame.VoxelWorld.MaxSupport end.*/

            /*CherryGame.VoxelWorld.IsSolid start.*/
            /**
             * Ô (x,y,z) có đặc không (đất, nước, cây, khối đã đặt).
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {number}     x    
             * @param   {number}     y    
             * @param   {number}     z
             * @return  {boolean}
             */
            IsSolid: function (x, y, z) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#IsSolid", this ); }

                this.EnsureInit();
                var i = this.Index(x, z);
                if (i < 0) {
                    return false;
                }
                if (y < 0) {
                    return true;
                }
                if (y + 0.001 < this.heights[i] * 0.5) {
                    return true;
                }
                var k = CherryGame.VoxelWorld.Key(x, y, z);
                return this.placed.containsKey(k) || this.solidSet.contains(k);
            },
            /*CherryGame.VoxelWorld.IsSolid end.*/

            /*CherryGame.VoxelWorld.AddPlaced start.*/
            /**
             * Ghi nhận khối đã đặt ở ô (x,y,z) với mặt trên tại độ cao topY.
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {number}    x       
             * @param   {number}    y       
             * @param   {number}    z       
             * @param   {number}    topY
             * @return  {void}
             */
            AddPlaced: function (x, y, z, topY) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#AddPlaced", this ); }

                this.EnsureInit();
                this.placed.setItem(CherryGame.VoxelWorld.Key(x, y, z), topY);
            },
            /*CherryGame.VoxelWorld.AddPlaced end.*/

            /*CherryGame.VoxelWorld.TryGetPlacedTop start.*/
            TryGetPlacedTop: function (x, y, z, topY) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#TryGetPlacedTop", this ); }

                this.EnsureInit();
                return this.placed.tryGetValue(CherryGame.VoxelWorld.Key(x, y, z), topY);
            },
            /*CherryGame.VoxelWorld.TryGetPlacedTop end.*/

            /*CherryGame.VoxelWorld.Raycast start.*/
            /**
             * Raycast voxel (DDA). Trả về ô trúng và pháp tuyến mặt trúng.
             *
             * @instance
             * @public
             * @this CherryGame.VoxelWorld
             * @memberof CherryGame.VoxelWorld
             * @param   {UnityEngine.Vector3}    origin     
             * @param   {UnityEngine.Vector3}    dir        
             * @param   {number}                 maxDist    
             * @param   {System.Int32}           hx         
             * @param   {System.Int32}           hy         
             * @param   {System.Int32}           hz         
             * @param   {System.Int32}           nx         
             * @param   {System.Int32}           ny         
             * @param   {System.Int32}           nz
             * @return  {boolean}
             */
            Raycast: function (origin, dir, maxDist, hx, hy, hz, nx, ny, nz) {
if ( TRACE ) { TRACE( "CherryGame.VoxelWorld#Raycast", this ); }

                hx.v = (hy.v = (hz.v = (nx.v = (ny.v = (nz.v = 0)))));
                if (dir.lengthSq() < 1E-08) {
                    return false;
                }
                dir.normalize();
                var x = Math.floor(origin.x), y = Math.floor(origin.y), z = Math.floor(origin.z);
                var sx = dir.x > 0 ? 1 : -1, sy = dir.y > 0 ? 1 : -1, sz = dir.z > 0 ? 1 : -1;
                var big = 1E+30;
                var dx = dir.x !== 0.0 ? Math.abs(1.0 / dir.x) : big;
                var dy = dir.y !== 0.0 ? Math.abs(1.0 / dir.y) : big;
                var dz = dir.z !== 0.0 ? Math.abs(1.0 / dir.z) : big;
                var tx = dir.x !== 0.0 ? (dir.x > 0 ? (((x + 1) | 0) - origin.x) : (origin.x - x)) * dx : big;
                var ty = dir.y !== 0.0 ? (dir.y > 0 ? (((y + 1) | 0) - origin.y) : (origin.y - y)) * dy : big;
                var tz = dir.z !== 0.0 ? (dir.z > 0 ? (((z + 1) | 0) - origin.z) : (origin.z - z)) * dz : big;
                var t = 0.0;
                var fx = 0, fy = 0, fz = 0;
                for (var i = 0; i < 512 && t <= maxDist; i = (i + 1) | 0) {
                    if (this.IsSolid(x, y, z)) {
                        hx.v = x;
                        hy.v = y;
                        hz.v = z;
                        nx.v = fx;
                        ny.v = fy;
                        nz.v = fz;
                        return true;
                    }
                    if (tx < ty && tx < tz) {
                        x = (x + sx) | 0;
                        t = tx;
                        tx += dx;
                        fx = (-sx) | 0;
                        fy = 0;
                        fz = 0;
                    } else if (ty < tz) {
                        y = (y + sy) | 0;
                        t = ty;
                        ty += dy;
                        fx = 0;
                        fy = (-sy) | 0;
                        fz = 0;
                    } else {
                        z = (z + sz) | 0;
                        t = tz;
                        tz += dz;
                        fx = 0;
                        fy = 0;
                        fz = (-sz) | 0;
                    }
                }
                return false;
            },
            /*CherryGame.VoxelWorld.Raycast end.*/


        }
    });
    /*CherryGame.VoxelWorld end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","CherryGame","UnityEngine","UnityEngine.UI","UnityEngine.EventSystems","System.Collections.Generic"];

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*CherryGame.BlockCharacter start.*/
    $m("CherryGame.BlockCharacter", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":2,"n":"SetHeldItem","t":8,"pi":[{"n":"item","pt":$n[1].ItemDefinition,"ps":0}],"sn":"SetHeldItem","rt":$n[0].Void,"p":[$n[1].ItemDefinition]},{"a":1,"n":"SetLayerRecursive","is":true,"t":8,"pi":[{"n":"go","pt":$n[2].GameObject,"ps":0},{"n":"layer","pt":$n[0].Int32,"ps":1}],"sn":"SetLayerRecursive","rt":$n[0].Void,"p":[$n[2].GameObject,$n[0].Int32]},{"a":2,"n":"SetMoveSpeed","t":8,"pi":[{"n":"normalized","pt":$n[0].Single,"ps":0}],"sn":"SetMoveSpeed","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"Swing","t":8,"sn":"Swing","rt":$n[0].Void},{"a":2,"n":"HeldItem","t":16,"rt":$n[1].ItemDefinition,"g":{"a":2,"n":"get_HeldItem","t":8,"rt":$n[1].ItemDefinition,"fg":"HeldItem"},"fn":"HeldItem"},{"a":2,"n":"body","t":4,"rt":$n[2].Transform,"sn":"body"},{"a":2,"n":"equipDuration","t":4,"rt":$n[0].Single,"sn":"equipDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"equipT","t":4,"rt":$n[0].Single,"sn":"equipT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"handSocket","t":4,"rt":$n[2].Transform,"sn":"handSocket"},{"a":2,"n":"head","t":4,"rt":$n[2].Transform,"sn":"head"},{"a":1,"n":"held","t":4,"rt":$n[2].GameObject,"sn":"held"},{"a":1,"n":"heldItem","t":4,"rt":$n[1].ItemDefinition,"sn":"heldItem"},{"at":[new UnityEngine.HeaderAttribute("Holding")],"a":2,"n":"holdArmPitch","t":4,"rt":$n[0].Single,"sn":"holdArmPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Idle")],"a":2,"n":"idleSway","t":4,"rt":$n[0].Single,"sn":"idleSway","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"leftArm","t":4,"rt":$n[2].Transform,"sn":"leftArm"},{"a":2,"n":"leftLeg","t":4,"rt":$n[2].Transform,"sn":"leftLeg"},{"a":1,"n":"phase","t":4,"rt":$n[0].Single,"sn":"phase","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"rightArm","t":4,"rt":$n[2].Transform,"sn":"rightArm"},{"a":2,"n":"rightLeg","t":4,"rt":$n[2].Transform,"sn":"rightLeg"},{"a":1,"n":"smoothSpeed","t":4,"rt":$n[0].Single,"sn":"smoothSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"speed","t":4,"rt":$n[0].Single,"sn":"speed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"swingDuration","t":4,"rt":$n[0].Single,"sn":"swingDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"swingT","t":4,"rt":$n[0].Single,"sn":"swingT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"walkCycleSpeed","t":4,"rt":$n[0].Single,"sn":"walkCycleSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Walk")],"a":2,"n":"walkSwing","t":4,"rt":$n[0].Single,"sn":"walkSwing","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CherryGame.BlockCharacter end.*/

    /*CherryGame.BlockPlacer start.*/
    $m("CherryGame.BlockPlacer", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"BaseOffset","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"BaseOffset","rt":$n[0].Single,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"CanPlaceAt","t":8,"pi":[{"n":"it","pt":$n[1].ItemDefinition,"ps":0},{"n":"x","pt":$n[0].Int32,"ps":1},{"n":"y","pt":$n[0].Int32,"ps":2},{"n":"z","pt":$n[0].Int32,"ps":3}],"sn":"CanPlaceAt","rt":$n[0].Boolean,"p":[$n[1].ItemDefinition,$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"CurrentItem","t":8,"sn":"CurrentItem","rt":$n[1].ItemDefinition},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":2,"n":"TryPlace","t":8,"sn":"TryPlace","rt":$n[0].Boolean,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"UpdateTarget","t":8,"sn":"UpdateTarget","rt":$n[0].Void},{"a":2,"n":"HasTarget","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_HasTarget","t":8,"rt":$n[0].Boolean,"fg":"HasTarget","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"HasTarget"},{"a":2,"n":"PlacedCount","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_PlacedCount","t":8,"rt":$n[0].Int32,"fg":"PlacedCount","box":function ($v) { return Bridge.box($v, System.Int32);}},"s":{"a":1,"n":"set_PlacedCount","t":8,"p":[$n[0].Int32],"rt":$n[0].Void,"fs":"PlacedCount"},"fn":"PlacedCount"},{"a":2,"n":"OnPlaced","t":4,"rt":Function,"sn":"OnPlaced"},{"at":[new UnityEngine.TooltipAttribute("V\u1ecb tr\u00ed t\u00e2m ng\u1eafm tr\u00ean m\u00e0n h\u00ecnh (0..1)")],"a":2,"n":"aimViewport","t":4,"rt":$n[2].Vector2,"sn":"aimViewport"},{"a":2,"n":"cam","t":4,"rt":$n[2].Camera,"sn":"cam"},{"a":2,"n":"character","t":4,"rt":$n[1].BlockCharacter,"sn":"character"},{"a":1,"n":"hasTarget","t":4,"rt":$n[0].Boolean,"sn":"hasTarget","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"hotbar","t":4,"rt":$n[1].Hotbar,"sn":"hotbar"},{"a":2,"n":"maxBlocks","t":4,"rt":$n[0].Int32,"sn":"maxBlocks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.TooltipAttribute("Khung vi\u1ec1n hi\u1ec3n th\u1ecb \u00f4 s\u1ebd \u0111\u1eb7t")],"a":2,"n":"outline","t":4,"rt":$n[2].Transform,"sn":"outline"},{"at":[new UnityEngine.TooltipAttribute("N\u01a1i ch\u1ee9a c\u00e1c kh\u1ed1i \u0111\u00e3 \u0111\u1eb7t")],"a":2,"n":"placedRoot","t":4,"rt":$n[2].Transform,"sn":"placedRoot"},{"a":2,"n":"player","t":4,"rt":$n[2].Transform,"sn":"player"},{"a":2,"n":"playerHeight","t":4,"rt":$n[0].Single,"sn":"playerHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"playerRadius","t":4,"rt":$n[0].Single,"sn":"playerRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Kho\u1ea3ng c\u00e1ch t\u1ed1i \u0111a t\u1eeb nh\u00e2n v\u1eadt t\u1edbi \u00f4 \u0111\u1eb7t")],"a":2,"n":"reach","t":4,"rt":$n[0].Single,"sn":"reach","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"tOffset","t":4,"rt":$n[0].Single,"sn":"tOffset","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"tx","t":4,"rt":$n[0].Int32,"sn":"tx","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"ty","t":4,"rt":$n[0].Int32,"sn":"ty","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"tz","t":4,"rt":$n[0].Int32,"sn":"tz","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"world","t":4,"rt":$n[1].VoxelWorld,"sn":"world"},{"a":1,"backing":true,"n":"<PlacedCount>k__BackingField","t":4,"rt":$n[0].Int32,"sn":"PlacedCount","box":function ($v) { return Bridge.box($v, System.Int32);}}]}; }, $n);
    /*CherryGame.BlockPlacer end.*/

    /*CherryGame.GameAudio start.*/
    $m("CherryGame.GameAudio", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":1,"n":"Play","t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0},{"n":"pitch","pt":$n[0].Single,"ps":1}],"sn":"Play","rt":$n[0].Void,"p":[$n[2].AudioClip,$n[0].Single]},{"a":2,"n":"PlayClick","t":8,"sn":"PlayClick","rt":$n[0].Void},{"a":2,"n":"PlayPlace","t":8,"pi":[{"n":"overrideClip","pt":$n[2].AudioClip,"ps":0}],"sn":"PlayPlace","rt":$n[0].Void,"p":[$n[2].AudioClip]},{"a":2,"n":"SetMuted","t":8,"pi":[{"n":"muted","pt":$n[0].Boolean,"ps":0}],"sn":"SetMuted","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[1].GameAudio,"sn":"Instance"},{"a":2,"n":"clickClip","t":4,"rt":$n[2].AudioClip,"sn":"clickClip"},{"a":2,"n":"pitchRange","t":4,"rt":$n[2].Vector2,"sn":"pitchRange"},{"at":[new UnityEngine.TooltipAttribute("\u00c2m \u0111\u1eb7t kh\u1ed1i m\u1eb7c \u0111\u1ecbnh (ch\u1ecdn ng\u1eabu nhi\u00ean)")],"a":2,"n":"placeClips","t":4,"rt":System.Array.type(UnityEngine.AudioClip),"sn":"placeClips"},{"at":[new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"sfxVolume","t":4,"rt":$n[0].Single,"sn":"sfxVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"source","t":4,"rt":$n[2].AudioSource,"sn":"source"}]}; }, $n);
    /*CherryGame.GameAudio end.*/

    /*CherryGame.Hotbar start.*/
    $m("CherryGame.Hotbar", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Deselect","t":8,"sn":"Deselect","rt":$n[0].Void},{"a":2,"n":"Refresh","t":8,"sn":"Refresh","rt":$n[0].Void},{"at":[new UnityEngine.ContextMenu.ctor("X\u1ebfp l\u1ea1i \u00f4")],"a":2,"n":"Relayout","t":8,"sn":"Relayout","rt":$n[0].Void},{"a":2,"n":"Select","t":8,"pi":[{"n":"index","pt":$n[0].Int32,"ps":0}],"sn":"Select","rt":$n[0].Void,"p":[$n[0].Int32]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"SelectedItem","t":16,"rt":$n[1].ItemDefinition,"g":{"a":2,"n":"get_SelectedItem","t":8,"rt":$n[1].ItemDefinition,"fg":"SelectedItem"},"fn":"SelectedItem"},{"a":2,"n":"OnSelected","t":4,"rt":Function,"sn":"OnSelected"},{"a":2,"n":"character","t":4,"rt":$n[1].BlockCharacter,"sn":"character"},{"a":2,"n":"iconSize","t":4,"rt":$n[0].Single,"sn":"iconSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"icons","t":4,"rt":System.Array.type(UnityEngine.UI.Image),"sn":"icons"},{"a":2,"n":"itemNameLabel","t":4,"rt":$n[3].Text,"sn":"itemNameLabel"},{"a":2,"n":"items","t":4,"rt":System.Array.type(CherryGame.ItemDefinition),"sn":"items"},{"a":2,"n":"labelDuration","t":4,"rt":$n[0].Single,"sn":"labelDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"labelRenderer","t":4,"rt":$n[2].CanvasRenderer,"sn":"labelRenderer"},{"a":1,"n":"labelTimer","t":4,"rt":$n[0].Single,"sn":"labelTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("-1 = b\u1eaft \u0111\u1ea7u tay kh\u00f4ng")],"a":2,"n":"selected","t":4,"rt":$n[0].Int32,"sn":"selected","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"selector","t":4,"rt":$n[2].RectTransform,"sn":"selector"},{"a":2,"n":"selectorSize","t":4,"rt":$n[0].Single,"sn":"selectorSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("B\u1ed1 c\u1ee5c \u00f4 (chu\u1ed9t ph\u1ea3i component > X\u1ebfp l\u1ea1i \u00f4)")],"a":2,"n":"slotSize","t":4,"rt":$n[0].Single,"sn":"slotSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"slotSpacing","t":4,"rt":$n[0].Single,"sn":"slotSpacing","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"slots","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"slots"}]}; }, $n);
    /*CherryGame.Hotbar end.*/

    /*CherryGame.HotbarSlot start.*/
    $m("CherryGame.HotbarSlot", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"hotbar","t":4,"rt":$n[1].Hotbar,"sn":"hotbar"},{"a":2,"n":"index","t":4,"rt":$n[0].Int32,"sn":"index","box":function ($v) { return Bridge.box($v, System.Int32);}}]}; }, $n);
    /*CherryGame.HotbarSlot end.*/

    /*CherryGame.IntroCard start.*/
    $m("CherryGame.IntroCard", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"AnimateTo","t":8,"pi":[{"n":"target","pt":$n[0].Single,"ps":0}],"sn":"AnimateTo","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"Apply","t":8,"pi":[{"n":"k","pt":$n[0].Single,"ps":0}],"sn":"Apply","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"OnCardClicked","t":8,"sn":"OnCardClicked","rt":$n[0].Void},{"a":1,"n":"OnReady","t":8,"sn":"OnReady","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"TargetScale","t":8,"sn":"TargetScale","rt":$n[0].Single,"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"IsOpen","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsOpen","t":8,"rt":$n[0].Boolean,"fg":"IsOpen","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsOpen"},{"at":[new UnityEngine.TooltipAttribute("Th\u1eddi gian thu nh\u1ecf / ph\u00f3ng to (gi\u00e2y)")],"a":2,"n":"animDuration","t":4,"rt":$n[0].Single,"sn":"animDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"animating","t":4,"rt":$n[0].Boolean,"sn":"animating","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.HeaderAttribute("References")],"a":2,"n":"card","t":4,"rt":$n[2].RectTransform,"sn":"card"},{"a":2,"n":"cardButton","t":4,"rt":$n[3].Button,"sn":"cardButton"},{"a":2,"n":"content","t":4,"rt":$n[2].CanvasGroup,"sn":"content"},{"a":2,"n":"dim","t":4,"rt":$n[3].Image,"sn":"dim"},{"a":1,"n":"dimAlpha","t":4,"rt":$n[0].Single,"sn":"dimAlpha","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"from","t":4,"rt":$n[0].Single,"sn":"from","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"idle","t":4,"rt":$n[0].Single,"sn":"idle","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"introText","t":4,"rt":$n[0].String,"sn":"introText"},{"a":2,"n":"luna","t":4,"rt":$n[1].LunaController,"sn":"luna"},{"a":2,"n":"minimizedSlot","t":4,"rt":$n[2].RectTransform,"sn":"minimizedSlot"},{"a":1,"n":"open","t":4,"rt":$n[0].Boolean,"sn":"open","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"openPos","t":4,"rt":$n[2].Vector3,"sn":"openPos"},{"a":1,"n":"openScale","t":4,"rt":$n[0].Single,"sn":"openScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"readyButton","t":4,"rt":$n[3].Button,"sn":"readyButton"},{"a":2,"n":"readyLabel","t":4,"rt":$n[3].Text,"sn":"readyLabel"},{"a":2,"n":"readyText","t":4,"rt":$n[0].String,"sn":"readyText"},{"a":1,"n":"started","t":4,"rt":$n[0].Boolean,"sn":"started","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"t","t":4,"rt":$n[0].Single,"sn":"t","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"titleLabel","t":4,"rt":$n[3].Text,"sn":"titleLabel"},{"a":1,"n":"to","t":4,"rt":$n[0].Single,"sn":"to","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"tutorial","t":4,"rt":$n[1].Tutorial,"sn":"tutorial"}]}; }, $n);
    /*CherryGame.IntroCard end.*/

    /*CherryGame.PlaceShape start.*/
    $m("CherryGame.PlaceShape", function () { return {"att":257,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Cube","is":true,"t":4,"rt":$n[1].PlaceShape,"sn":"Cube","box":function ($v) { return Bridge.box($v, CherryGame.PlaceShape, System.Enum.toStringFn(CherryGame.PlaceShape));}},{"a":2,"n":"Door","is":true,"t":4,"rt":$n[1].PlaceShape,"sn":"Door","box":function ($v) { return Bridge.box($v, CherryGame.PlaceShape, System.Enum.toStringFn(CherryGame.PlaceShape));}},{"a":2,"n":"Slab","is":true,"t":4,"rt":$n[1].PlaceShape,"sn":"Slab","box":function ($v) { return Bridge.box($v, CherryGame.PlaceShape, System.Enum.toStringFn(CherryGame.PlaceShape));}}]}; }, $n);
    /*CherryGame.PlaceShape end.*/

    /*CherryGame.ItemDefinition start.*/
    $m("CherryGame.ItemDefinition", function () { return {"att":1048577,"a":2,"at":[Bridge.apply(new UnityEngine.CreateAssetMenuAttribute(), {
        menuName: "Cherry Game/Item Definition", fileName: "NewItem"
    } )],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"displayName","t":4,"rt":$n[0].String,"sn":"displayName"},{"a":2,"n":"heldEuler","t":4,"rt":$n[2].Vector3,"sn":"heldEuler"},{"at":[new UnityEngine.HeaderAttribute("T\u01b0 th\u1ebf c\u1ea7m (local trong socket tay ph\u1ea3i)")],"a":2,"n":"heldPosition","t":4,"rt":$n[2].Vector3,"sn":"heldPosition"},{"at":[new UnityEngine.TooltipAttribute("Prefab hi\u1ec3n th\u1ecb khi c\u1ea7m v\u00e0 khi \u0111\u1eb7t xu\u1ed1ng (kh\u1ed1i 1x1, t\u00e2m \u1edf gi\u1eefa)")],"a":2,"n":"heldPrefab","t":4,"rt":$n[2].GameObject,"sn":"heldPrefab"},{"a":2,"n":"heldScale","t":4,"rt":$n[0].Single,"sn":"heldScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"icon","t":4,"rt":$n[2].Sprite,"sn":"icon"},{"at":[new UnityEngine.TooltipAttribute("\u00c2m thanh khi \u0111\u1eb7t (\u0111\u1ec3 tr\u1ed1ng = \u00e2m m\u1eb7c \u0111\u1ecbnh)")],"a":2,"n":"placeSound","t":4,"rt":$n[2].AudioClip,"sn":"placeSound"},{"at":[new UnityEngine.HeaderAttribute("\u0110\u1eb7t xu\u1ed1ng")],"a":2,"n":"placeable","t":4,"rt":$n[0].Boolean,"sn":"placeable","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"shape","t":4,"rt":$n[1].PlaceShape,"sn":"shape","box":function ($v) { return Bridge.box($v, CherryGame.PlaceShape, System.Enum.toStringFn(CherryGame.PlaceShape));}}]}; }, $n);
    /*CherryGame.ItemDefinition end.*/

    /*CherryGame.LunaController start.*/
    $m("CherryGame.LunaController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"ClickCTA","t":8,"sn":"ClickCTA","rt":$n[0].Void},{"a":1,"n":"EaseOutBack","is":true,"t":8,"pi":[{"n":"x","pt":$n[0].Single,"ps":0}],"sn":"EaseOutBack","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"Install","t":8,"sn":"Install","rt":$n[0].Void},{"a":1,"n":"OnBlockPlaced","t":8,"sn":"OnBlockPlaced","rt":$n[0].Void},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":1,"n":"OnLunaMute","t":8,"sn":"OnLunaMute","rt":$n[0].Void},{"a":1,"n":"OnLunaPause","t":8,"sn":"OnLunaPause","rt":$n[0].Void},{"a":1,"n":"OnLunaResume","t":8,"sn":"OnLunaResume","rt":$n[0].Void},{"a":1,"n":"OnLunaUnmute","t":8,"sn":"OnLunaUnmute","rt":$n[0].Void},{"a":2,"n":"ShowEndCard","t":8,"sn":"ShowEndCard","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":2,"n":"StartGameplayTimer","t":8,"sn":"StartGameplayTimer","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"CtaLocked","t":16,"rt":$n[0].Boolean,"g":{"a":1,"n":"get_CtaLocked","t":8,"rt":$n[0].Boolean,"fg":"CtaLocked","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"CtaLocked"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"CTA","t":4,"rt":$n[5].List$1(UnityEngine.UI.Button),"sn":"CTA"},{"a":1,"n":"autoCtaFired","t":4,"rt":$n[0].Boolean,"sn":"autoCtaFired","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"backgroundButton","t":4,"rt":$n[3].Button,"sn":"backgroundButton"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Nh\u1ea1c n\u1ec1n (BGM)", 0, null)],"a":2,"n":"bgm","t":4,"rt":$n[2].AudioClip,"sn":"bgm"},{"at":[new UnityEngine.HeaderAttribute("References")],"a":2,"n":"bgmSource","t":4,"rt":$n[2].AudioSource,"sn":"bgmSource"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("\u00c2m l\u01b0\u1ee3ng BGM", -1, null, false, null),new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"bgmVolume","t":4,"rt":$n[0].Single,"sn":"bgmVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"blockCtaFired","t":4,"rt":$n[0].Boolean,"sn":"blockCtaFired","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"ctaButton","t":4,"rt":$n[3].Button,"sn":"ctaButton"},{"a":2,"n":"ctaLabel","t":4,"rt":$n[3].Text,"sn":"ctaLabel"},{"a":2,"n":"ctaRect","t":4,"rt":$n[2].RectTransform,"sn":"ctaRect"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Ch\u1eef n\u00fat CTA", -1, null, false, null)],"a":2,"n":"ctaText","t":4,"rt":$n[0].String,"sn":"ctaText"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("M\u1edf CTA (store) ngay khi \u0111\u1eb7t \u0111\u1ee7 N block (0 = t\u1eaft)", -1, null, false, null)],"a":2,"n":"endCardAfterBlocks","t":4,"rt":$n[0].Int32,"sn":"endCardAfterBlocks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Endcard: h\u1ebft th\u1eddi gian ch\u1edd th\u00ec t\u1ef1 m\u1edf store", -1, null, false, null)],"a":2,"n":"endCardAutoCta","t":4,"rt":$n[0].Boolean,"sn":"endCardAutoCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Endcard: ch\u1edd bao nhi\u00eau gi\u00e2y m\u1edbi CTA (tr\u01b0\u1edbc \u0111\u00f3 b\u1ea5m kh\u00f4ng c\u00f3 t\u00e1c d\u1ee5ng)", -1, null, false, null)],"a":2,"n":"endCardAutoCtaDelay","t":4,"rt":$n[0].Single,"sn":"endCardAutoCtaDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"endCardGroup","t":4,"rt":$n[2].CanvasGroup,"sn":"endCardGroup"},{"a":2,"n":"endCardRoot","t":4,"rt":$n[2].GameObject,"sn":"endCardRoot"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Hi\u1ec7n endcard sau (gi\u00e2y, 0 = t\u1eaft)", -1, null, false, null)],"a":2,"n":"endCardTime","t":4,"rt":$n[0].Single,"sn":"endCardTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"endTimer","t":4,"rt":$n[0].Single,"sn":"endTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"ended","t":4,"rt":$n[0].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.TooltipAttribute("\u1ea8n khi hi\u1ec7n endcard (joystick, hotbar, n\u00fat \u0111\u1eb7t, t\u00e2m ng\u1eafm\u2026)")],"a":2,"n":"hideOnEnd","t":4,"rt":System.Array.type(UnityEngine.GameObject),"sn":"hideOnEnd"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Image card", 0, null)],"a":2,"n":"imageCard","t":4,"rt":$n[2].Texture2D,"sn":"imageCard"},{"a":2,"n":"imageCard1","t":4,"rt":$n[3].Image,"sn":"imageCard1"},{"a":2,"n":"inGameCta","t":4,"rt":$n[3].Button,"sn":"inGameCta"},{"a":2,"n":"inGameCtaLabel","t":4,"rt":$n[3].Text,"sn":"inGameCtaLabel"},{"a":2,"n":"placer","t":4,"rt":$n[1].BlockPlacer,"sn":"placer"},{"a":2,"n":"playerController","t":4,"rt":$n[1].ThirdPersonController,"sn":"playerController"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Hi\u1ec7n n\u00fat CTA trong l\u00fac ch\u01a1i", -1, null, false, null)],"a":2,"n":"showInGameCta","t":4,"rt":$n[0].Boolean,"sn":"showInGameCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Ch\u1ec9 \u0111\u1ebfm gi\u1edd sau khi b\u1ea5m n\u00fat Ready \u1edf card m\u1edf \u0111\u1ea7u", -1, null, false, null)],"a":2,"n":"startTimerAfterReady","t":4,"rt":$n[0].Boolean,"sn":"startTimerAfterReady","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"timer","t":4,"rt":$n[0].Single,"sn":"timer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"timerStarted","t":4,"rt":$n[0].Boolean,"sn":"timerStarted","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"titleLabel","t":4,"rt":$n[3].Text,"sn":"titleLabel"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Ti\u00eau \u0111\u1ec1 endcard", -1, null, false, null)],"a":2,"n":"titleText","t":4,"rt":$n[0].String,"sn":"titleText"}]}; }, $n);
    /*CherryGame.LunaController end.*/

    /*CherryGame.PlaceButton start.*/
    $m("CherryGame.PlaceButton", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":1,"n":"OnItemChanged","t":8,"pi":[{"n":"it","pt":$n[1].ItemDefinition,"ps":0}],"sn":"OnItemChanged","rt":$n[0].Void,"p":[$n[1].ItemDefinition]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"background","t":4,"rt":$n[3].Image,"sn":"background"},{"a":2,"n":"hotbar","t":4,"rt":$n[1].Hotbar,"sn":"hotbar"},{"a":2,"n":"icon","t":4,"rt":$n[3].Image,"sn":"icon"},{"a":2,"n":"placer","t":4,"rt":$n[1].BlockPlacer,"sn":"placer"},{"a":2,"n":"pressScale","t":4,"rt":$n[0].Single,"sn":"pressScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"rt","t":4,"rt":$n[2].RectTransform,"sn":"rt"},{"a":1,"n":"scale","t":4,"rt":$n[0].Single,"sn":"scale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"targetScale","t":4,"rt":$n[0].Single,"sn":"targetScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CherryGame.PlaceButton end.*/

    /*CherryGame.PopIn start.*/
    $m("CherryGame.PopIn", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"duration","t":4,"rt":$n[0].Single,"sn":"duration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"t","t":4,"rt":$n[0].Single,"sn":"t","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"target","t":4,"rt":$n[2].Vector3,"sn":"target"}]}; }, $n);
    /*CherryGame.PopIn end.*/

    /*CherryGame.PulseScale start.*/
    $m("CherryGame.PulseScale", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"amount","t":4,"rt":$n[0].Single,"sn":"amount","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"speed","t":4,"rt":$n[0].Single,"sn":"speed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"t","t":4,"rt":$n[0].Single,"sn":"t","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CherryGame.PulseScale end.*/

    /*CherryGame.ResponsiveUI start.*/
    $m("CherryGame.ResponsiveUI", function () { return {"nested":[$n[1].ResponsiveUI.RectEntry,$n[1].ResponsiveUI.TextEntry],"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Apply","t":8,"sn":"Apply","rt":$n[0].Void},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"IsPortrait","is":true,"t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsPortrait","t":8,"rt":$n[0].Boolean,"fg":"IsPortrait","is":true,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsPortrait"},{"a":2,"n":"landscapeReference","t":4,"rt":$n[2].Vector2,"sn":"landscapeReference"},{"a":1,"n":"lastH","t":4,"rt":$n[0].Int32,"sn":"lastH","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastW","t":4,"rt":$n[0].Int32,"sn":"lastW","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"portraitReference","t":4,"rt":$n[2].Vector2,"sn":"portraitReference"},{"a":2,"n":"rects","t":4,"rt":System.Array.type(CherryGame.ResponsiveUI.RectEntry),"sn":"rects"},{"a":2,"n":"scaler","t":4,"rt":$n[3].CanvasScaler,"sn":"scaler"},{"a":2,"n":"texts","t":4,"rt":System.Array.type(CherryGame.ResponsiveUI.TextEntry),"sn":"texts"}]}; }, $n);
    /*CherryGame.ResponsiveUI end.*/

    /*CherryGame.ResponsiveUI+RectEntry start.*/
    $m("CherryGame.ResponsiveUI.RectEntry", function () { return {"td":$n[1].ResponsiveUI,"att":1056770,"a":2,"at":[new System.SerializableAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"at":[new UnityEngine.TooltipAttribute("B\u1ecf tick \u0111\u1ec3 script kh\u00f4ng \u0111\u1ee5ng t\u1edbi v\u1ecb tr\u00ed ph\u1ea7n t\u1eed n\u00e0y (t\u1ef1 k\u00e9o th\u1ea3 trong editor)")],"a":2,"n":"apply","t":4,"rt":$n[0].Boolean,"sn":"apply","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.TooltipAttribute("Kh\u00f4ng \u0111\u1ed5i localScale (ph\u1ea7n t\u1eed t\u1ef1 animate scale)")],"a":2,"n":"keepScale","t":4,"rt":$n[0].Boolean,"sn":"keepScale","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"landscapeAnchor","t":4,"rt":$n[2].Vector2,"sn":"landscapeAnchor"},{"a":2,"n":"landscapePos","t":4,"rt":$n[2].Vector2,"sn":"landscapePos"},{"a":2,"n":"landscapeScale","t":4,"rt":$n[0].Single,"sn":"landscapeScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"landscapeSize","t":4,"rt":$n[2].Vector2,"sn":"landscapeSize"},{"a":2,"n":"portraitAnchor","t":4,"rt":$n[2].Vector2,"sn":"portraitAnchor"},{"a":2,"n":"portraitPos","t":4,"rt":$n[2].Vector2,"sn":"portraitPos"},{"a":2,"n":"portraitScale","t":4,"rt":$n[0].Single,"sn":"portraitScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"portraitSize","t":4,"rt":$n[2].Vector2,"sn":"portraitSize"},{"a":2,"n":"target","t":4,"rt":$n[2].RectTransform,"sn":"target"}]}; }, $n);
    /*CherryGame.ResponsiveUI+RectEntry end.*/

    /*CherryGame.ResponsiveUI+TextEntry start.*/
    $m("CherryGame.ResponsiveUI.TextEntry", function () { return {"td":$n[1].ResponsiveUI,"att":1056770,"a":2,"at":[new System.SerializableAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"landscapeSize","t":4,"rt":$n[0].Int32,"sn":"landscapeSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"portraitSize","t":4,"rt":$n[0].Int32,"sn":"portraitSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"target","t":4,"rt":$n[3].Text,"sn":"target"}]}; }, $n);
    /*CherryGame.ResponsiveUI+TextEntry end.*/

    /*CherryGame.TextOutline start.*/
    $m("CherryGame.TextOutline", function () { return {"att":1048577,"a":2,"at":[new UnityEngine.RequireComponent.ctor(UnityEngine.UI.Text)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"Build","t":8,"sn":"Build","rt":$n[0].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"SetCopiesActive","t":8,"pi":[{"n":"on","pt":$n[0].Boolean,"ps":0}],"sn":"SetCopiesActive","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"Sync","t":8,"pi":[{"n":"force","pt":$n[0].Boolean,"ps":0}],"sn":"Sync","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"Ring","is":true,"t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"Ring","ro":true},{"a":1,"n":"copies","t":4,"rt":System.Array.type(UnityEngine.UI.Text),"sn":"copies"},{"a":1,"n":"dirs","t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"dirs"},{"a":1,"n":"lastAlpha","t":4,"rt":$n[0].Single,"sn":"lastAlpha","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"lastSize","t":4,"rt":$n[0].Int32,"sn":"lastSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastText","t":4,"rt":$n[0].String,"sn":"lastText"},{"a":2,"n":"outlineColor","t":4,"rt":$n[2].Color,"sn":"outlineColor"},{"a":2,"n":"shadow","t":4,"rt":$n[0].Boolean,"sn":"shadow","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"shadowColor","t":4,"rt":$n[2].Color,"sn":"shadowColor"},{"at":[new UnityEngine.TooltipAttribute("H\u01b0\u1edbng b\u00f3ng \u0111\u1ed5, nh\u00e2n v\u1edbi \u0111\u1ed9 d\u00e0y vi\u1ec1n")],"a":2,"n":"shadowDir","t":4,"rt":$n[2].Vector2,"sn":"shadowDir"},{"a":1,"n":"source","t":4,"rt":$n[3].Text,"sn":"source"},{"a":1,"n":"srcRt","t":4,"rt":$n[2].RectTransform,"sn":"srcRt"},{"at":[new UnityEngine.TooltipAttribute("\u0110\u1ed9 d\u00e0y vi\u1ec1n (px theo canvas). 0 = t\u1ef1 t\u00ednh theo c\u1ee1 ch\u1eef")],"a":2,"n":"thickness","t":4,"rt":$n[0].Single,"sn":"thickness","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CherryGame.TextOutline end.*/

    /*CherryGame.ThirdPersonCamera start.*/
    $m("CherryGame.ThirdPersonCamera", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"HandleDrag","t":8,"sn":"HandleDrag","rt":$n[0].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":2,"n":"DragAccum","t":16,"rt":$n[0].Single,"g":{"a":2,"n":"get_DragAccum","t":8,"rt":$n[0].Single,"fg":"DragAccum","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"s":{"a":1,"n":"set_DragAccum","t":8,"p":[$n[0].Single],"rt":$n[0].Void,"fs":"DragAccum"},"fn":"DragAccum"},{"at":[new UnityEngine.TooltipAttribute("T\u1ed1c \u0111\u1ed9 t\u1ef1 quay camera v\u1ec1 sau l\u01b0ng khi \u0111ang di chuy\u1ec3n")],"a":2,"n":"autoFollow","t":4,"rt":$n[0].Single,"sn":"autoFollow","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"autoFollowDelay","t":4,"rt":$n[0].Single,"sn":"autoFollowDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"camComp","t":4,"rt":$n[2].Camera,"sn":"camComp"},{"a":2,"n":"collisionSteps","t":4,"rt":$n[0].Int32,"sn":"collisionSteps","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"currentDistance","t":4,"rt":$n[0].Single,"sn":"currentDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"distance","t":4,"rt":$n[0].Single,"sn":"distance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"dragFinger","t":4,"rt":$n[0].Int32,"sn":"dragFinger","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"dragSensitivity","t":4,"rt":$n[0].Single,"sn":"dragSensitivity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"groundClearance","t":4,"rt":$n[0].Single,"sn":"groundClearance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"inputEnabled","t":4,"rt":$n[0].Boolean,"sn":"inputEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"landscapeFov","t":4,"rt":$n[0].Single,"sn":"landscapeFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"lastDragTime","t":4,"rt":$n[0].Single,"sn":"lastDragTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"lastPos","t":4,"rt":$n[2].Vector2,"sn":"lastPos"},{"a":1,"n":"lastTargetPos","t":4,"rt":$n[2].Vector3,"sn":"lastTargetPos"},{"a":2,"n":"maxPitch","t":4,"rt":$n[0].Single,"sn":"maxPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"minDistance","t":4,"rt":$n[0].Single,"sn":"minDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"minPitch","t":4,"rt":$n[0].Single,"sn":"minPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"mouseDrag","t":4,"rt":$n[0].Boolean,"sn":"mouseDrag","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"pitch","t":4,"rt":$n[0].Single,"sn":"pitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"pivotOffset","t":4,"rt":$n[2].Vector3,"sn":"pivotOffset"},{"at":[new UnityEngine.HeaderAttribute("M\u00e0n h\u00ecnh d\u1ecdc"),new UnityEngine.TooltipAttribute("Nh\u00e2n kho\u1ea3ng c\u00e1ch camera khi m\u00e0n h\u00ecnh d\u1ecdc (nh\u00ecn r\u1ed9ng h\u01a1n)")],"a":2,"n":"portraitDistanceMul","t":4,"rt":$n[0].Single,"sn":"portraitDistanceMul","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"portraitFov","t":4,"rt":$n[0].Single,"sn":"portraitFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"portraitShoulderMul","t":4,"rt":$n[0].Single,"sn":"portraitShoulderMul","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("L\u1ec7ch camera sang ph\u1ea3i (qua vai) \u0111\u1ec3 t\u00e2m ng\u1eafm kh\u00f4ng b\u1ecb nh\u00e2n v\u1eadt che")],"a":2,"n":"shoulderOffset","t":4,"rt":$n[0].Single,"sn":"shoulderOffset","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"target","t":4,"rt":$n[2].Transform,"sn":"target"},{"a":2,"n":"world","t":4,"rt":$n[1].VoxelWorld,"sn":"world"},{"a":1,"n":"yaw","t":4,"rt":$n[0].Single,"sn":"yaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"backing":true,"n":"<DragAccum>k__BackingField","t":4,"rt":$n[0].Single,"sn":"DragAccum","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CherryGame.ThirdPersonCamera end.*/

    /*CherryGame.ThirdPersonController start.*/
    $m("CherryGame.ThirdPersonController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"Respawn","t":8,"sn":"Respawn","rt":$n[0].Void},{"a":2,"n":"SetInputEnabled","t":8,"pi":[{"n":"on","pt":$n[0].Boolean,"ps":0}],"sn":"SetInputEnabled","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"bodyHeight","t":4,"rt":$n[0].Single,"sn":"bodyHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"cameraTransform","t":4,"rt":$n[2].Transform,"sn":"cameraTransform"},{"a":2,"n":"character","t":4,"rt":$n[1].BlockCharacter,"sn":"character"},{"a":2,"n":"fallRespawnY","t":4,"rt":$n[0].Single,"sn":"fallRespawnY","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"gravity","t":4,"rt":$n[0].Single,"sn":"gravity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"inputEnabled","t":4,"rt":$n[0].Boolean,"sn":"inputEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"joystick","t":4,"rt":$n[1].VirtualJoystick,"sn":"joystick"},{"a":2,"n":"moveSpeed","t":4,"rt":$n[0].Single,"sn":"moveSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"radius","t":4,"rt":$n[0].Single,"sn":"radius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"spawnPos","t":4,"rt":$n[2].Vector3,"sn":"spawnPos"},{"a":1,"n":"spawnRot","t":4,"rt":$n[2].Quaternion,"sn":"spawnRot"},{"a":2,"n":"stepHeight","t":4,"rt":$n[0].Single,"sn":"stepHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"stepUpSpeed","t":4,"rt":$n[0].Single,"sn":"stepUpSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"turnSpeed","t":4,"rt":$n[0].Single,"sn":"turnSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"verticalVelocity","t":4,"rt":$n[0].Single,"sn":"verticalVelocity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"world","t":4,"rt":$n[1].VoxelWorld,"sn":"world"}]}; }, $n);
    /*CherryGame.ThirdPersonController end.*/

    /*CherryGame.Tutorial start.*/
    $m("CherryGame.Tutorial", function () { return {"nested":[$n[1].Tutorial.Step],"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"AnimateHand","t":8,"sn":"AnimateHand","rt":$n[0].Void},{"a":2,"n":"Begin","t":8,"sn":"Begin","rt":$n[0].Void},{"a":1,"n":"GoTo","t":8,"pi":[{"n":"s","pt":$n[1].Tutorial.Step,"ps":0}],"sn":"GoTo","rt":$n[0].Void,"p":[$n[1].Tutorial.Step]},{"a":1,"n":"Highlight","t":8,"pi":[{"n":"target","pt":$n[2].RectTransform,"ps":0}],"sn":"Highlight","rt":$n[0].Void,"p":[$n[2].RectTransform]},{"a":1,"n":"SetHandAlpha","t":8,"pi":[{"n":"a","pt":$n[0].Single,"ps":0}],"sn":"SetHandAlpha","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"SetPaused","t":8,"pi":[{"n":"p","pt":$n[0].Boolean,"ps":0}],"sn":"SetPaused","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"TapAt","t":8,"pi":[{"n":"target","pt":$n[2].RectTransform,"ps":0},{"n":"press","out":true,"pt":$n[0].Single,"ps":1}],"sn":"TapAt","rt":$n[0].Void,"p":[$n[2].RectTransform,$n[0].Single]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"cam","t":4,"rt":$n[1].ThirdPersonCamera,"sn":"cam"},{"at":[new UnityEngine.TooltipAttribute("L\u1edbp ph\u1ee7 n\u1ec1n \u0111en khi \u0111ang h\u01b0\u1edbng d\u1eabn")],"a":2,"n":"dim","t":4,"rt":$n[3].Image,"sn":"dim"},{"at":[new UnityEngine.TooltipAttribute("Gi\u1eef l\u1edbp ph\u1ee7 \u0111en \u1edf b\u01b0\u1edbc xoay g\u00f3c nh\u00ecn")],"a":2,"n":"dimDuringLook","t":4,"rt":$n[0].Boolean,"sn":"dimDuringLook","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"dragStart","t":4,"rt":$n[0].Single,"sn":"dragStart","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"fade","t":4,"rt":$n[0].Single,"sn":"fade","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"firstSlot","t":4,"rt":$n[2].RectTransform,"sn":"firstSlot"},{"a":2,"n":"group","t":4,"rt":$n[2].CanvasGroup,"sn":"group"},{"at":[new UnityEngine.HeaderAttribute("References")],"a":2,"n":"hand","t":4,"rt":$n[2].RectTransform,"sn":"hand"},{"a":2,"n":"handImage","t":4,"rt":$n[3].Image,"sn":"handImage"},{"at":[new UnityEngine.TooltipAttribute("Sorting order c\u1ee7a b\u00e0n tay (lu\u00f4n n\u1eb1m tr\u00ean c\u00f9ng m\u1ecdi UI)")],"a":2,"n":"handSortingOrder","t":4,"rt":$n[0].Int32,"sn":"handSortingOrder","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.TooltipAttribute("Sorting order c\u1ee7a ph\u1ea7n t\u1eed \u0111\u01b0\u1ee3c l\u00e0m n\u1ed5i (ph\u1ea3i l\u1edbn h\u01a1n Canvas h\u01b0\u1edbng d\u1eabn)")],"a":2,"n":"highlightSortingOrder","t":4,"rt":$n[0].Int32,"sn":"highlightSortingOrder","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.HeaderAttribute("L\u1edbp ph\u1ee7 \u0111en"),new UnityEngine.TooltipAttribute("\u0110\u01b0a \u00f4/n\u00fat \u0111ang \u0111\u01b0\u1ee3c ch\u1ec9 l\u00ean tr\u00ean l\u1edbp ph\u1ee7 \u0111en")],"a":2,"n":"highlightTarget","t":4,"rt":$n[0].Boolean,"sn":"highlightTarget","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"highlighted","t":4,"rt":$n[2].Canvas,"sn":"highlighted"},{"a":2,"n":"hintLabel","t":4,"rt":$n[3].Text,"sn":"hintLabel"},{"a":2,"n":"hintLook","t":4,"rt":$n[0].String,"sn":"hintLook"},{"a":2,"n":"hintMove","t":4,"rt":$n[0].String,"sn":"hintMove"},{"a":2,"n":"hintPlace","t":4,"rt":$n[0].String,"sn":"hintPlace"},{"a":2,"n":"hintSelect","t":4,"rt":$n[0].String,"sn":"hintSelect"},{"a":2,"n":"hotbar","t":4,"rt":$n[1].Hotbar,"sn":"hotbar"},{"at":[new UnityEngine.TooltipAttribute("C\u00f3 b\u01b0\u1edbc h\u01b0\u1edbng d\u1eabn k\u00e9o joystick hay kh\u00f4ng")],"a":2,"n":"includeMoveStep","t":4,"rt":$n[0].Boolean,"sn":"includeMoveStep","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.TooltipAttribute("H\u00ecnh \u221e cho b\u01b0\u1edbc xoay g\u00f3c nh\u00ecn")],"a":2,"n":"infinity","t":4,"rt":$n[2].RectTransform,"sn":"infinity"},{"at":[new UnityEngine.HeaderAttribute("B\u00e0n tay (tinh ch\u1ec9nh v\u1ecb tr\u00ed/chuy\u1ec3n \u0111\u1ed9ng)"),new UnityEngine.TooltipAttribute("Th\u1eddi gian 1 v\u00f2ng \u221e (gi\u00e2y)")],"a":2,"n":"infinityCycle","t":4,"rt":$n[0].Single,"sn":"infinityCycle","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Ch\u1eef d\u01b0\u1edbi h\u00ecnh \u221e")],"a":2,"n":"infinityLabel","t":4,"rt":$n[3].Text,"sn":"infinityLabel"},{"at":[new UnityEngine.TooltipAttribute("Bi\u00ean \u0111\u1ed9 theo chi\u1ec1u ngang h\u00ecnh \u221e (t\u1ec9 l\u1ec7 n\u1eeda b\u1ec1 r\u1ed9ng)")],"a":2,"n":"infinityScale","t":4,"rt":$n[0].Single,"sn":"infinityScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"joy","t":4,"rt":$n[1].VirtualJoystick,"sn":"joy"},{"a":2,"n":"joystick","t":4,"rt":$n[2].RectTransform,"sn":"joystick"},{"at":[new UnityEngine.TooltipAttribute("Bi\u00ean \u0111\u1ed9 k\u00e9o joystick, theo t\u1ec9 l\u1ec7 b\u00e1n k\u00ednh joystick")],"a":2,"n":"joystickRadius","t":4,"rt":$n[0].Single,"sn":"joystickRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Ng\u01b0\u1ee1ng b\u1eaft \u0111\u1ea7u thao t\u00e1c (v\u01b0\u1ee3t qua l\u00e0 sang b\u01b0\u1edbc ti\u1ebfp)")],"a":2,"n":"lookStartPixels","t":4,"rt":$n[0].Single,"sn":"lookStartPixels","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"moveStartInput","t":4,"rt":$n[0].Single,"sn":"moveStartInput","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"paused","t":4,"rt":$n[0].Boolean,"sn":"paused","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"placeButton","t":4,"rt":$n[2].RectTransform,"sn":"placeButton"},{"a":1,"n":"placedStart","t":4,"rt":$n[0].Int32,"sn":"placedStart","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"placer","t":4,"rt":$n[1].BlockPlacer,"sn":"placer"},{"a":2,"n":"player","t":4,"rt":$n[2].Transform,"sn":"player"},{"a":1,"n":"step","t":4,"rt":$n[1].Tutorial.Step,"sn":"step","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":1,"n":"t","t":4,"rt":$n[0].Single,"sn":"t","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"tapCycle","t":4,"rt":$n[0].Single,"sn":"tapCycle","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("\u0110\u1ed9 l\u1ec7ch b\u00e0n tay tr\u01b0\u1edbc khi nh\u1ea5n (px)")],"a":2,"n":"tapOffset","t":4,"rt":$n[2].Vector2,"sn":"tapOffset"},{"at":[new UnityEngine.TooltipAttribute("G\u00f3c xoay b\u00e0n tay khi ch\u1ea1m (\u00fap xu\u1ed1ng t\u1eeb ph\u00eda tr\u00ean)")],"a":2,"n":"tapRotation","t":4,"rt":$n[0].Single,"sn":"tapRotation","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"tutorialEnabled","t":4,"rt":$n[0].Boolean,"sn":"tutorialEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*CherryGame.Tutorial end.*/

    /*CherryGame.Tutorial+Step start.*/
    $m("CherryGame.Tutorial.Step", function () { return {"td":$n[1].Tutorial,"att":259,"a":1,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Done","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Done","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":2,"n":"Idle","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Idle","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":2,"n":"Look","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Look","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":2,"n":"Move","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Move","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":2,"n":"Place","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Place","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}},{"a":2,"n":"Select","is":true,"t":4,"rt":$n[1].Tutorial.Step,"sn":"Select","box":function ($v) { return Bridge.box($v, CherryGame.Tutorial.Step, System.Enum.toStringFn(CherryGame.Tutorial.Step));}}]}; }, $n);
    /*CherryGame.Tutorial+Step end.*/

    /*CherryGame.VirtualJoystick start.*/
    $m("CherryGame.VirtualJoystick", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"e","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"IsPressed","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsPressed","t":8,"rt":$n[0].Boolean,"fg":"IsPressed","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_IsPressed","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"IsPressed"},"fn":"IsPressed"},{"a":2,"n":"Value","t":16,"rt":$n[2].Vector2,"g":{"a":2,"n":"get_Value","t":8,"rt":$n[2].Vector2,"fg":"Value"},"s":{"a":1,"n":"set_Value","t":8,"p":[$n[2].Vector2],"rt":$n[0].Void,"fs":"Value"},"fn":"Value"},{"a":2,"n":"background","t":4,"rt":$n[2].RectTransform,"sn":"background"},{"at":[new UnityEngine.RangeAttribute(0.0, 0.5)],"a":2,"n":"deadZone","t":4,"rt":$n[0].Single,"sn":"deadZone","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"knob","t":4,"rt":$n[2].RectTransform,"sn":"knob"},{"a":1,"backing":true,"n":"<IsPressed>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"IsPressed","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"backing":true,"n":"<Value>k__BackingField","t":4,"rt":$n[2].Vector2,"sn":"Value"}]}; }, $n);
    /*CherryGame.VirtualJoystick end.*/

    /*CherryGame.VoxelWorld start.*/
    $m("CherryGame.VoxelWorld", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"AddPlaced","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2},{"n":"topY","pt":$n[0].Single,"ps":3}],"sn":"AddPlaced","rt":$n[0].Void,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Single]},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"ColumnSupport","t":8,"pi":[{"n":"x","pt":$n[0].Single,"ps":0},{"n":"z","pt":$n[0].Single,"ps":1},{"n":"feetY","pt":$n[0].Single,"ps":2},{"n":"step","pt":$n[0].Single,"ps":3},{"n":"body","pt":$n[0].Single,"ps":4}],"sn":"ColumnSupport","rt":$n[0].Single,"p":[$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"EnsureInit","t":8,"sn":"EnsureInit","rt":$n[0].Void},{"a":2,"n":"InBounds","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"z","pt":$n[0].Int32,"ps":1}],"sn":"InBounds","rt":$n[0].Boolean,"p":[$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Index","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"z","pt":$n[0].Int32,"ps":1}],"sn":"Index","rt":$n[0].Int32,"p":[$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"IsSolid","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"IsSolid","rt":$n[0].Boolean,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"Key","is":true,"t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"Key","rt":$n[0].Int32,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"MaxSupport","t":8,"pi":[{"n":"p","pt":$n[2].Vector3,"ps":0},{"n":"r","pt":$n[0].Single,"ps":1},{"n":"step","pt":$n[0].Single,"ps":2},{"n":"body","pt":$n[0].Single,"ps":3}],"sn":"MaxSupport","rt":$n[0].Single,"p":[$n[2].Vector3,$n[0].Single,$n[0].Single,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"MaxWalkable","t":8,"pi":[{"n":"p","pt":$n[2].Vector3,"ps":0},{"n":"r","pt":$n[0].Single,"ps":1}],"sn":"MaxWalkable","rt":$n[0].Single,"p":[$n[2].Vector3,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":2,"n":"Raycast","t":8,"pi":[{"n":"origin","pt":$n[2].Vector3,"ps":0},{"n":"dir","pt":$n[2].Vector3,"ps":1},{"n":"maxDist","pt":$n[0].Single,"ps":2},{"n":"hx","out":true,"pt":$n[0].Int32,"ps":3},{"n":"hy","out":true,"pt":$n[0].Int32,"ps":4},{"n":"hz","out":true,"pt":$n[0].Int32,"ps":5},{"n":"nx","out":true,"pt":$n[0].Int32,"ps":6},{"n":"ny","out":true,"pt":$n[0].Int32,"ps":7},{"n":"nz","out":true,"pt":$n[0].Int32,"ps":8}],"sn":"Raycast","rt":$n[0].Boolean,"p":[$n[2].Vector3,$n[2].Vector3,$n[0].Single,$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"SurfaceAt","t":8,"pi":[{"n":"x","pt":$n[0].Single,"ps":0},{"n":"z","pt":$n[0].Single,"ps":1}],"sn":"SurfaceAt","rt":$n[0].Single,"p":[$n[0].Single,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"TryGetPlacedTop","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2},{"n":"topY","out":true,"pt":$n[0].Single,"ps":3}],"sn":"TryGetPlacedTop","rt":$n[0].Boolean,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"WalkableAt","t":8,"pi":[{"n":"x","pt":$n[0].Single,"ps":0},{"n":"z","pt":$n[0].Single,"ps":1}],"sn":"WalkableAt","rt":$n[0].Single,"p":[$n[0].Single,$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"PlacedCount","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_PlacedCount","t":8,"rt":$n[0].Int32,"fg":"PlacedCount","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"PlacedCount"},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[1].VoxelWorld,"sn":"Instance"},{"a":2,"n":"OutsideHeight","is":true,"t":4,"rt":$n[0].Single,"sn":"OutsideHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("1 = kh\u00f4ng \u0111i v\u00e0o \u0111\u01b0\u1ee3c (th\u00e2n c\u00e2y, n\u01b0\u1edbc, ngo\u00e0i map)"),new UnityEngine.HideInInspector()],"a":2,"n":"blocked","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"blocked"},{"at":[new UnityEngine.TooltipAttribute("\u0110\u1ed9 cao m\u1eb7t \u0111\u1ea5t m\u1ed7i c\u1ed9t, \u0111\u01a1n v\u1ecb n\u1eeda block (gi\u00e1 tr\u1ecb * 0.5 = y)"),new UnityEngine.HideInInspector()],"a":2,"n":"heights","t":4,"rt":$n[0].Array.type(System.Int32),"sn":"heights"},{"a":2,"n":"originX","t":4,"rt":$n[0].Int32,"sn":"originX","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"originZ","t":4,"rt":$n[0].Int32,"sn":"originZ","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"placed","t":4,"rt":$n[5].Dictionary$2(System.Int32,System.Single),"sn":"placed"},{"a":2,"n":"sizeX","t":4,"rt":$n[0].Int32,"sn":"sizeX","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"sizeZ","t":4,"rt":$n[0].Int32,"sn":"sizeZ","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"solidSet","t":4,"rt":$n[5].HashSet$1(System.Int32),"sn":"solidSet"},{"at":[new UnityEngine.TooltipAttribute("\u00d4 voxel c\u1ee7a c\u00e2y (th\u00e2n + l\u00e1), key = VoxelWorld.Key(x,y,z)"),new UnityEngine.HideInInspector()],"a":2,"n":"staticSolids","t":4,"rt":$n[0].Array.type(System.Int32),"sn":"staticSolids"}]}; }, $n);
    /*CherryGame.VoxelWorld end.*/

    }});
