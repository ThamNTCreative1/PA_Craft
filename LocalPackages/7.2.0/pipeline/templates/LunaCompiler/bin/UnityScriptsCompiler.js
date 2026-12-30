/**
 * @version 1.0.9816.25551
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*EndCardLayout start.*/
    Bridge.define("EndCardLayout", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                PortraitSize: null,
                LandscapeSize: null
            },
            ctors: {
                init: function () {
                    this.PortraitSize = new UnityEngine.Vector2();
                    this.LandscapeSize = new UnityEngine.Vector2();
                    this.PortraitSize = new pc.Vec2( 760.0, 1180.0 );
                    this.LandscapeSize = new pc.Vec2( 1560.0, 760.0 );
                }
            },
            methods: {
                /*EndCardLayout.Place:static start.*/
                Place: function (r, x, y) {
                    var c = new pc.Vec2( 0.5, 0.5 );
                    r.anchorMin = c.$clone();
                    r.anchorMax = c.$clone();
                    r.pivot = c.$clone();
                    r.anchoredPosition = new pc.Vec2( x, y );
                },
                /*EndCardLayout.Place:static end.*/


            }
        },
        fields: {
            content: null,
            title: null,
            titleShadow: null,
            card: null,
            playNow: null,
            startTime: 0
        },
        methods: {
            /*EndCardLayout.OnEnable start.*/
            OnEnable: function () {
                this.startTime = UnityEngine.Time.time;
                this.Layout();
            },
            /*EndCardLayout.OnEnable end.*/

            /*EndCardLayout.OnRectTransformDimensionsChange start.*/
            OnRectTransformDimensionsChange: function () {
                if (UnityEngine.Component.op_Inequality(this.content, null)) {
                    this.Layout();
                }
            },
            /*EndCardLayout.OnRectTransformDimensionsChange end.*/

            /*EndCardLayout.Update start.*/
            Update: function () {
                this.Layout();
            },
            /*EndCardLayout.Update end.*/

            /*EndCardLayout.Layout start.*/
            Layout: function () {
                var area = Bridge.cast(this.transform, UnityEngine.RectTransform).rect.$clone();
                if (area.width <= 0.0 || area.height <= 0.0) {
                    return;
                }
                var landscape = area.width > area.height;
                var need = landscape ? EndCardLayout.LandscapeSize.$clone() : EndCardLayout.PortraitSize.$clone();
                this.content.sizeDelta = need.$clone();

                if (landscape) {
                    EndCardLayout.Place(this.card, -400.0, 0.0);
                    EndCardLayout.Place(this.title, 360.0, 170.0);
                    EndCardLayout.Place(this.titleShadow, 366.0, 164.0);
                    EndCardLayout.Place(this.playNow, 360.0, -170.0);
                } else {
                    EndCardLayout.Place(this.title, 0.0, 515.0);
                    EndCardLayout.Place(this.titleShadow, 6.0, 509.0);
                    EndCardLayout.Place(this.card, 0.0, 30.0);
                    EndCardLayout.Place(this.playNow, 0.0, -480.0);
                }

                var fit = area.height * 0.92 / need.y;
                var fitW = area.width * 0.92 / need.x;
                if (fitW < fit) {
                    fit = fitW;
                }
                if (fit > 1.15) {
                    fit = 1.15;
                }

                var t = UnityEngine.Time.time - this.startTime;
                var k = t / 0.35;
                var pop = k >= 1.0 ? 1.0 : 1.0 + Math.sin(k * UnityEngine.Mathf.PI) * 0.12 - (1.0 - k) * (1.0 - k);
                if (pop < 0.0) {
                    pop = 0.0;
                }
                this.content.localScale = new pc.Vec3( fit * pop, fit * pop, 1.0 );

                var beat = 1.0 + Math.abs(Math.sin(t * 3.2)) * 0.07;
                this.playNow.localScale = new pc.Vec3( beat, beat, 1.0 );
            },
            /*EndCardLayout.Layout end.*/


        }
    });
    /*EndCardLayout end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*MonsterGame start.*/
    Bridge.define("MonsterGame", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            monster: null,
            castle: null,
            cam: null,
            progressFill: null,
            tutorial: null,
            ctaButton: null,
            progressFillImage: null,
            tutorialHand: null,
            endCard: null,
            endContent: null,
            playNow: null,
            canvasRect: null,
            sfx: null,
            bgmSource: null,
            footstepClip: null,
            smashClip: null,
            clicksToEnd: 0,
            bgmClip: null,
            bgmVolume: 0,
            sfxVolume: 0,
            reach: 0,
            walkSpeed: 0,
            turnSpeed: 0,
            camDistance: 0,
            camHeight: 0,
            mapRadius: 0,
            fitMargin: 0,
            camDir: null,
            portraitDistanceMul: 0,
            idleHintDelay: 0,
            footRadius: 0,
            intactRadius: 0,
            mapMargin: 0,
            impactDist: 0,
            smashRadius: 0,
            endFraction: 0,
            hitIndex: 0,
            queued: 0,
            queuedPoint: null,
            busy: false,
            started: false,
            ended: false,
            shake: 0,
            idleTimer: 0,
            progress: 0,
            progressShown: 0,
            camT: null,
            monT: null,
            introHold: 0,
            introDuration: 0,
            introRadius: 0,
            followDist: 0,
            followHeight: 0,
            lookHeight: 0,
            lookAhead: 0,
            sideAngle: 0,
            camYawSpeed: 0,
            camClearance: 0,
            introT: 0,
            introDone: false,
            introSpeed: 0,
            camYaw: 0,
            camYawInit: false,
            sideCur: 0,
            sideInit: false,
            sideTimer: 0,
            debugText: null,
            debugTrace: false,
            errorText: null
        },
        ctors: {
            init: function () {
                this.camDir = new UnityEngine.Vector3();
                this.queuedPoint = new UnityEngine.Vector3();
                this.clicksToEnd = 7;
                this.bgmVolume = 0.5;
                this.sfxVolume = 1.0;
                this.reach = 8.0;
                this.walkSpeed = 6.0;
                this.turnSpeed = 70.0;
                this.camDistance = 62.0;
                this.camHeight = 6.0;
                this.mapRadius = 24.0;
                this.fitMargin = 0.95;
                this.camDir = new pc.Vec3( 0.65, 0.85, -0.55 );
                this.portraitDistanceMul = 1.3;
                this.idleHintDelay = 2.0;
                this.footRadius = 1.8;
                this.intactRadius = 2.5;
                this.mapMargin = 3.0;
                this.impactDist = 7.0;
                this.smashRadius = 7.5;
                this.endFraction = 0.98;
                this.introHold = 1.0;
                this.introDuration = 2.6;
                this.introRadius = 60.0;
                this.followDist = 17.0;
                this.followHeight = 7.0;
                this.lookHeight = 6.0;
                this.lookAhead = 6.0;
                this.sideAngle = 28.0;
                this.camYawSpeed = 3.5;
                this.camClearance = 3.0;
                this.introSpeed = 1.0;
                this.debugTrace = false;
                this.errorText = "";
            }
        },
        methods: {
            /*MonsterGame.Start start.*/
            Start: function () {
                this.camT = this.cam.transform;
                this.monT = this.monster.transform;
                this.ctaButton.gameObject.SetActive(false);
                this.ctaButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OnCTA));
                this.monster.onFootstep = Bridge.fn.cacheBind(this, this.OnFootstep);

                // quái đứng sẵn trên map (vị trí đặt trong scene), quay mặt về vùng đầu tiên
                var face = this.castle.NearestStructure$1(this.monT.position, 4.0).sub( this.monT.position ); // quay mặt vào nhà gần nhất
                face.y = 0.0;
                if (face.lengthSq() > 0.01) {
                    this.monT.rotation = new pc.Quat().lookRotation( face.clone().normalize(), pc.Vec3.UP.clone() );
                }
                this.SetProgress(0.0);
                this.UpdateCamera(1.0);

                if (UnityEngine.Component.op_Inequality(this.bgmSource, null) && this.bgmClip != null) {
                    this.bgmSource.clip = this.bgmClip;
                    this.bgmSource.loop = true;
                    this.bgmSource.volume = this.bgmVolume;
                    this.bgmSource.Play();
                }
            },
            /*MonsterGame.Start end.*/

            /*MonsterGame.Update start.*/
            Update: function () {
                if (!this.ended && UnityEngine.Input.GetMouseButtonDown(0)) {
                    if (!this.introDone) {
                        this.introSpeed = 3.5;
                    } else {
                        this.OnTap();
                    }
                }
                if (this.debugTrace && VoxelVillage.LastError != null && UnityEngine.MonoBehaviour.op_Inequality(this.debugText, null) && !Bridge.referenceEquals(this.debugText.text, VoxelVillage.LastError)) {
                    this.debugText.gameObject.SetActive(true);
                    this.debugText.text = VoxelVillage.LastError;
                }

                if (!this.busy && !this.ended) {
                    this.idleTimer += UnityEngine.Time.deltaTime;
                }
                var showHint = this.introDone && !this.ended && !this.busy && (this.hitIndex === 0 || this.idleTimer > this.idleHintDelay);
                if (this.tutorial.gameObject.activeSelf !== showHint) {
                    this.tutorial.gameObject.SetActive(showHint);
                }
                if (showHint) {
                    var s = 1.0 + Math.sin(UnityEngine.Time.time * 7.0) * 0.08;
                    this.tutorial.localScale = new pc.Vec3( s, s, 1.0 );
                }

                if (UnityEngine.Component.op_Inequality(this.tutorialHand, null)) {
                    if (this.tutorialHand.gameObject.activeSelf !== showHint) {
                        this.tutorialHand.gameObject.SetActive(showHint);
                    }
                    if (showHint) {
                        this.UpdateHand();
                    }
                }

                this.progressShown = UnityEngine.Mathf.MoveTowards(this.progressShown, this.progress, UnityEngine.Time.deltaTime * 1.5);
                if (UnityEngine.MonoBehaviour.op_Inequality(this.progressFillImage, null)) {
                    this.progressFillImage.fillAmount = this.progressShown;
                } else {
                    this.progressFill.anchorMax = new pc.Vec2( this.progressShown, 1.0 );
                }

                var dt = UnityEngine.Time.deltaTime;
                this.UpdateCamera(1.0 - UnityEngine.Mathf.Exp(-3.5 * dt));
                if (this.shake > 0.0) {
                    this.shake -= dt * 2.2;
                    if (this.shake < 0.0) {
                        this.shake = 0.0;
                    }
                }
            },
            /*MonsterGame.Update end.*/

            /*MonsterGame.InMap start.*/
            InMap: function (p) {
                var ct = this.castle.transform;
                var s = ct.lossyScale.x;
                var l = p.$clone().sub( ct.position );
                return Math.abs(l.x) <= (this.castle.mapHalfExtents.x - this.mapMargin) * s && Math.abs(l.z) <= (this.castle.mapHalfExtents.y - this.mapMargin) * s;
            },
            /*MonsterGame.InMap end.*/

            /*MonsterGame.ClampInMap start.*/
            ClampInMap: function (p) {
                var ct = this.castle.transform;
                var s = ct.lossyScale.x;
                var hx = (this.castle.mapHalfExtents.x - this.mapMargin) * s;
                var hz = (this.castle.mapHalfExtents.y - this.mapMargin) * s;
                var l = p.$clone().sub( ct.position );
                if (l.x > hx) {
                    l.x = hx;
                }
                if (l.x < -hx) {
                    l.x = -hx;
                }
                if (l.z > hz) {
                    l.z = hz;
                }
                if (l.z < -hz) {
                    l.z = -hz;
                }
                var r = ct.position.$clone().add( l );
                r.y = this.monT.position.y;
                return r.$clone();
            },
            /*MonsterGame.ClampInMap end.*/

            /*MonsterGame.FootHeight start.*/
            FootHeight: function (p) {
                var h = this.castle.StandHeightAt(p);
                var v = this.castle.StandHeightAt(p.$clone().add( new pc.Vec3( this.footRadius, 0.0, 0.0 ) ));
                if (v > h) {
                    h = v;
                }
                v = this.castle.StandHeightAt(p.$clone().sub( new pc.Vec3( this.footRadius, 0.0, 0.0 ) ));
                if (v > h) {
                    h = v;
                }
                v = this.castle.StandHeightAt(p.$clone().add( new pc.Vec3( 0.0, 0.0, this.footRadius ) ));
                if (v > h) {
                    h = v;
                }
                v = this.castle.StandHeightAt(p.$clone().sub( new pc.Vec3( 0.0, 0.0, this.footRadius ) ));
                if (v > h) {
                    h = v;
                }
                return h;
            },
            /*MonsterGame.FootHeight end.*/

            /*MonsterGame.ChooseStand start.*/
            ChooseStand: function (target) {
                var m = this.monT.position.$clone();
                var to = target.$clone().sub( m );
                to.y = 0.0;
                var best = m.$clone();
                var bestScore = 3.40282347E+38;
                // đứng tại chỗ nếu đã trong tầm và chỗ đứng thấp
                if (to.length() <= this.reach) {
                    best = m.$clone();
                    bestScore = this.FootHeight(m) * 3.0;
                }
                for (var ring = 0; ring < 2; ring = (ring + 1) | 0) {
                    var rad = ring === 0 ? this.reach : this.reach * 0.7;
                    for (var i = 0; i < 16; i = (i + 1) | 0) {
                        var a = i * UnityEngine.Mathf.PI / 8.0;
                        var p = this.ClampInMap(target.$clone().add( new pc.Vec3( Math.cos(a), 0.0, Math.sin(a) ).clone().scale( rad ) ));
                        var score = this.FootHeight(p) * 3.0 + (p.$clone().sub( m )).length() * 0.3;
                        if (score < bestScore) {
                            bestScore = score;
                            best = p.$clone();
                        }
                    }
                }
                best.y = m.y;
                return best.$clone();
            },
            /*MonsterGame.ChooseStand end.*/

            /*MonsterGame.LateUpdate start.*/
            LateUpdate: function () {
                var p = this.monT.position.$clone();
                var h = this.FootHeight(p);
                p.y = UnityEngine.Mathf.MoveTowards(p.y, h, UnityEngine.Time.deltaTime * (h > p.y ? 12.0 : 15.0));
                this.monT.position = p.$clone();
            },
            /*MonsterGame.LateUpdate end.*/

            /*MonsterGame.CamPos start.*/
            CamPos: function (yaw, mp, mul) {
                var back = new pc.Quat().setFromEulerAngles_Unity( 0.0, yaw, 0.0 ).transformVector( new pc.Vec3( 0, 0, 1 ) );
                var p = mp.$clone().sub( back.$clone().clone().scale( this.followDist ).clone().scale( mul ) ).add( pc.Vec3.UP.clone().clone().scale( this.followHeight ).clone().scale( mul ) );
                // giữ khoảng trống quanh camera (không sát tường/tháp bên cạnh)
                var under = this.castle.HeightAt(p);
                var r = this.camClearance;
                var v = this.castle.HeightAt(p.$clone().add( new pc.Vec3( r, 0.0, 0.0 ) ));
                if (v > under) {
                    under = v;
                }
                v = this.castle.HeightAt(p.$clone().sub( new pc.Vec3( r, 0.0, 0.0 ) ));
                if (v > under) {
                    under = v;
                }
                v = this.castle.HeightAt(p.$clone().add( new pc.Vec3( 0.0, 0.0, r ) ));
                if (v > under) {
                    under = v;
                }
                v = this.castle.HeightAt(p.$clone().sub( new pc.Vec3( 0.0, 0.0, r ) ));
                if (v > under) {
                    under = v;
                }
                under += 2.0;
                if (p.y < under) {
                    p.y = under;
                }
                return p.$clone();
            },
            /*MonsterGame.CamPos end.*/

            /*MonsterGame.RaiseNeeded start.*/
            RaiseNeeded: function (p, seeTo) {
                // nhìn thấy đầu, ngực quái và chỗ sắp đập
                var mp = this.monT.position.$clone();
                var fwd = this.monT.forward.$clone();
                fwd.y = 0.0;
                var t0 = mp.$clone().add( pc.Vec3.UP.clone().clone().scale( 9.0 ) ), t1 = seeTo.$clone(), t2 = mp.$clone().add( fwd.clone().normalize().$clone().clone().scale( (this.lookAhead + 2.0) ) ).add( pc.Vec3.UP.clone().clone().scale( 4.0 ) );
                for (var it = 0; it < 8; it = (it + 1) | 0) {
                    if (!this.Blocked(t0, p) && !this.Blocked(t1, p)) {
                        return it;
                    }
                    p.y += 2.5;
                }
                return 8;
            },
            /*MonsterGame.RaiseNeeded end.*/

            /*MonsterGame.Blocked start.*/
            Blocked: function (from, to) {
                for (var k = 1; k < 12; k = (k + 1) | 0) {
                    var q = new pc.Vec3().lerp( from, to, k / 12.0 );
                    if (q.y < this.castle.HeightAt(q) + 0.3) {
                        return true;
                    }
                }
                return false;
            },
            /*MonsterGame.Blocked end.*/

            /*MonsterGame.UpdateCamera start.*/
            UpdateCamera: function (lerp) {
                var aspect = UnityEngine.Screen.width / UnityEngine.Screen.height;
                var mf = this.monT.forward.$clone();
                mf.y = 0.0;
                if (mf.lengthSq() < 0.0001) {
                    mf = new pc.Vec3( 0, 0, 1 );
                }
                mf.normalize();
                var aspectMul = aspect < 1.0 ? this.portraitDistanceMul : 1.0;
                var mp = this.monT.position.$clone();
                var seeTo = mp.$clone().add( pc.Vec3.UP.clone().clone().scale( (this.lookHeight + 1.0) ) );
                var monYaw = Math.atan2(mf.x, mf.z) * UnityEngine.Mathf.Rad2Deg;
                // chọn góc lệch không bị nhà che (ưu tiên góc đang dùng), cùng mức thì giữ góc cũ
                this.sideTimer -= UnityEngine.Time.deltaTime;
                if (!this.sideInit) {
                    this.sideCur = this.sideAngle;
                    this.sideInit = true;
                }
                if (this.sideTimer <= 0.0) {
                    this.sideTimer = 0.2;
                    var bestSide = this.sideCur;
                    var bestRaise = this.RaiseNeeded(this.CamPos(monYaw + this.sideCur, mp.$clone(), aspectMul), seeTo.$clone());
                    if (bestRaise > 0) {
                        var cands = System.Array.init([
                            this.sideAngle, 
                            -this.sideAngle, 
                            0.0, 
                            this.sideAngle * 1.8, 
                            -this.sideAngle * 1.8, 
                            this.sideAngle * 2.8, 
                            -this.sideAngle * 2.8
                        ], System.Single);
                        for (var c = 0; c < cands.length; c = (c + 1) | 0) {
                            var r = this.RaiseNeeded(this.CamPos(monYaw + cands[c], mp.$clone(), aspectMul), seeTo.$clone());
                            if (r < bestRaise) {
                                bestRaise = r;
                                bestSide = cands[c];
                            }
                        }
                    }
                    this.sideCur = bestSide;
                }
                var wantYaw = monYaw + this.sideCur;
                if (!this.camYawInit) {
                    this.camYaw = wantYaw;
                    this.camYawInit = true;
                }
                this.camYaw = UnityEngine.Mathf.LerpAngle(this.camYaw, wantYaw, 1.0 - UnityEngine.Mathf.Exp(-this.camYawSpeed * UnityEngine.Time.deltaTime));
                var playPos = this.CamPos(this.camYaw, mp.$clone(), aspectMul);
                playPos.y += this.RaiseNeeded(playPos.$clone(), seeTo.$clone()) * 2.5;
                var look = mp.$clone().add( pc.Vec3.UP.clone().clone().scale( this.lookHeight ) ).add( mf.$clone().clone().scale( this.lookAhead ) );
                var playRot = new pc.Quat().lookRotation( look.$clone().sub( playPos ), pc.Vec3.UP.clone() );

                if (!this.introDone) {
                    this.introT += UnityEngine.Time.deltaTime * this.introSpeed;
                    var halfV = this.cam.fieldOfView * 0.5 * UnityEngine.Mathf.Deg2Rad;
                    var halfH = Math.atan(Math.tan(halfV) * aspect);
                    var half = halfH < halfV ? halfH : halfV;
                    var dist = this.introRadius * this.fitMargin / Math.sin(half);
                    var focus = this.castle.transform.position.$clone().add( pc.Vec3.UP.clone().clone().scale( this.camHeight ) );
                    var introPos = focus.$clone().add( this.camDir.clone().normalize().$clone().clone().scale( dist ) );
                    var introRot = new pc.Quat().lookRotation( this.camDir.clone().normalize().$clone().scale( -1 ), pc.Vec3.UP.clone() );
                    var k = Math.max(0, Math.min(1, (this.introT - this.introHold) / this.introDuration));
                    var e = k * k * (3.0 - 2.0 * k);
                    this.camT.position = new pc.Vec3().lerp( introPos, playPos, e ).add( pc.Vec3.UP.clone().clone().scale( (Math.sin(e * UnityEngine.Mathf.PI) * 0.12 * dist) ) );
                    this.camT.rotation = new pc.Quat().slerpUnclamped( introRot, playRot, pc.math.clamp( e, 0, 1 ) );
                    if (k >= 1.0) {
                        this.introDone = true;
                    }
                } else {
                    this.camT.position = new pc.Vec3().lerp( this.camT.position, playPos, lerp );
                    this.camT.rotation = new pc.Quat().slerpUnclamped( this.camT.rotation, playRot, pc.math.clamp( lerp, 0, 1 ) );
                }
                if (this.shake > 0.0) {
                    this.camT.position = this.camT.position.$clone().add( new pc.Vec3( UnityEngine.Random.Range$1(-1.0, 1.0), UnityEngine.Random.Range$1(-1.0, 1.0), 0.0 ).clone().scale( this.shake ).clone().scale( 0.45 ) );
                }
            },
            /*MonsterGame.UpdateCamera end.*/

            /*MonsterGame.UpdateHand start.*/
            UpdateHand: function () {
                var $t;
                var fwd = this.monT.forward.$clone();
                fwd.y = 0.0;
                var world = this.monT.position.$clone().add( fwd.clone().normalize().$clone().clone().scale( this.impactDist ) );
                world.y = this.castle.HeightAt(world);
                var sp = this.cam.WorldToScreenPoint(world);
                var cycle = ($t = UnityEngine.Time.time * 1.2, $t - Math.floor($t / 1.0) * 1.0);
                var press = cycle < 0.5 ? Math.sin(cycle * 2.0 * UnityEngine.Mathf.PI) : 0.0; // nhấn rồi nhả
                var k = this.tutorialHand.lossyScale.x;
                this.tutorialHand.position = new pc.Vec3( sp.x + 30.0 * k * (1.0 - press), sp.y - 30.0 * k * (1.0 - press), 0.0 );
                var s = 1.0 - press * 0.15;
                this.tutorialHand.localScale = new pc.Vec3( s, s, 1.0 );
            },
            /*MonsterGame.UpdateHand end.*/

            /*MonsterGame.SetProgress start.*/
            SetProgress: function (v) {
                this.progress = v;
            },
            /*MonsterGame.SetProgress end.*/

            /*MonsterGame.PickPoint start.*/
            PickPoint: function (screenPos) {
                var ray = this.cam.ScreenPointToRay(screenPos);
                var step = 0.5;
                for (var t = 0.0; t < 400.0; t += step) {
                    var p = ray.GetPoint(t);
                    if (p.y <= this.castle.HeightAt(p)) {
                        return p.$clone();
                    }
                }
                // trượt ra ngoài map: lấy giao với mặt sân
                var groundY = this.castle.transform.position.y + this.castle.groundHeight * this.castle.transform.lossyScale.y;
                if (Math.abs(ray.direction.y) > 0.001) {
                    var k = (groundY - ray.origin.y) / ray.direction.y;
                    if (k > 0.0) {
                        return ray.GetPoint(k);
                    }
                }
                return this.monT.position.$clone().add( this.monT.forward.$clone().clone().scale( this.reach ) );
            },
            /*MonsterGame.PickPoint end.*/

            /*MonsterGame.OnTap start.*/
            OnTap: function () {
                var p = new UnityEngine.Vector3();
                try {
                    p = this.PickPoint(UnityEngine.Input.mousePosition);
                } catch (e) {
                    e = System.Exception.create(e);
                    this.ShowError("pick", e);
                    p = this.monT.position.$clone().add( this.monT.forward.$clone().clone().scale( this.reach ) );
                }
                this.OnTapAt(p);
            },
            /*MonsterGame.OnTap end.*/

            /*MonsterGame.ShowError start.*/
            ShowError: function (where, e) {
                var msg = "ERR " + (where || "") + ": " + (e.Message || "");
                UnityEngine.Debug.LogError$2(msg);
                this.errorText = msg;
                this.Trace(msg);
            },
            /*MonsterGame.ShowError end.*/

            /*MonsterGame.Trace start.*/
            Trace: function (step) {
                if (UnityEngine.MonoBehaviour.op_Equality(this.debugText, null) || !this.debugTrace) {
                    return;
                }
                this.debugText.gameObject.SetActive(true);
                this.debugText.text = (step || "") + ((this.errorText.length > 0 ? "\n" + (this.errorText || "") : "") || "");
            },
            /*MonsterGame.Trace end.*/

            /*MonsterGame.OnTapAt start.*/
            OnTapAt: function (point) {
                this.idleTimer = 0.0;
                if (!this.started) {
                    this.started = true;
                    Luna.Unity.LifeCycle.GameStarted();
                }
                if (this.busy) {
                    // nhớ chỗ click gần nhất, đập tiếp sau khi xong cú hiện tại
                    this.queued = 1;
                    this.queuedPoint = point.$clone();
                    return;
                }
                this.Trace("0 tap");
                this.StartCoroutine$1(this.Attack(point.$clone()));
            },
            /*MonsterGame.OnTapAt end.*/

            /*MonsterGame.Attack start.*/
            Attack: function (click) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    m,
                    dir,
                    clickDist,
                    region,
                    hitS,
                    freeS,
                    p,
                    r,
                    e,
                    go,
                    stand,
                    fwd,
                    nb,
                    e1,
                    e2,
                    need,
                    frac,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.busy = true;
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( true ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 13;
                                        continue;
                                }
                                case 2: {
                                    // Dò theo hướng click: nhà còn nguyên đầu tiên chắn đường là mục tiêu.
                                        // Quái không đi xuyên nhà: chỉ bước lên phần đã bị phá phía trước.
                                        m = this.monT.position.$clone();
                                        dir = click.$clone().sub( m );
                                        dir.y = 0.0;
                                        clickDist = dir.length();
                                        if (clickDist < 0.01) {
                                            $step = 13;
                                            continue;
                                        }
                                        dir = dir.$clone().scale( 1.0 / ( clickDist ) );

                                        region = -1;
                                        hitS = 0.0;
                                        freeS = 0.0; // quãng đường trống (đã phá / sân) đi được, còn trong map
                                        try {
                                            for (var s = 1.0; s <= clickDist + this.reach; s += 0.5) {
                                                p = m.$clone().add( dir.$clone().clone().scale( s ) );
                                                if (!this.InMap(p)) {
                                                    break;
                                                }
                                                r = this.castle.RegionAt(p);
                                                if (r >= 0) {
                                                    region = r;
                                                    hitS = s;
                                                    break;
                                                }
                                                freeS = s;
                                            }
                                        } catch (e) {
                                            e = System.Exception.create(e);
                                            this.ShowError("scan", e);
                                            region = 0; // lỗi dò -> vẫn đập tại chỗ theo hướng click
                                            hitS = this.reach * 0.5;
                                        }
                                        this.Trace("1 scan region=" + region + " hit=" + System.Single.format(hitS));

                                        if (region < 0) {
                                            $step = 3;
                                            continue;
                                        } else  {
                                            $step = 5;
                                            continue;
                                        }
                                }
                                case 3: {
                                    // hướng click trống hết -> chỉ tiến lên tới chỗ click (trong map), chưa có gì để đập
                                        go = clickDist < freeS ? clickDist : freeS;
                                        $enumerator.current = this.monster.StartCoroutine$1(this.monster.WalkTo(m.$clone().add( dir.$clone().clone().scale( go ) ), m.$clone().add( dir.$clone().clone().scale( (go + 1.0) ) ), this.walkSpeed, this.turnSpeed));
                                        $step = 4;
                                        return true;
                                }
                                case 4: {
                                    $step = 8;
                                    continue;
                                }
                                case 5: {
                                    // nhà chắn trong tầm tay -> đứng yên quay rồi đập; xa hơn -> tiến lên phần đã phá cho tới khi trong tầm
                                        stand = m.$clone();
                                        if (hitS > this.reach * 0.8) {
                                            stand = m.$clone().add( dir.$clone().clone().scale( (hitS - this.reach * 0.7) ) );
                                        }
                                        $enumerator.current = this.monster.StartCoroutine$1(this.monster.WalkTo(stand.$clone(), m.$clone().add( dir.$clone().clone().scale( hitS ) ), this.walkSpeed, this.turnSpeed));
                                        $step = 6;
                                        return true;
                                }
                                case 6: {
                                    this.Trace("2 walked");
                                        $enumerator.current = this.monster.StartCoroutine$1(this.monster.SmashDown());
                                        $step = 7;
                                        return true;
                                }
                                case 7: {
                                    this.Trace("3 smashed");
                                        // chỉ phá vùng tròn PHÍA TRƯỚC mặt quái (nơi 2 tay đập xuống)
                                        fwd = this.monT.forward.$clone();
                                        fwd.y = 0.0;
                                        fwd.normalize();
                                        try {
                                            nb = this.castle.BreakArea(this.monT.position.$clone().add( fwd.$clone().clone().scale( this.impactDist ) ), this.smashRadius, this.monT.position.$clone(), fwd.$clone());
                                            this.Trace("4 broken=" + nb + " total=" + this.castle.Count);
                                        } catch (e1) {
                                            e1 = System.Exception.create(e1);
                                            this.ShowError("break", e1);
                                        }
                                        try {
                                            if (UnityEngine.Component.op_Inequality(this.sfx, null) && this.smashClip != null) {
                                                this.sfx.PlayOneShot$1(this.smashClip, this.sfxVolume);
                                            }
                                        } catch (e2) {
                                            e2 = System.Exception.create(e2);
                                            this.ShowError("sfx", e2);
                                        }
                                    $step = 8;
                                    continue;
                                }
                                case 8: {
                                    if (region < 0) {
                                            if (this.queued > 0) {
                                                this.queued = 0;
                                                click = this.queuedPoint.$clone();
                                                $step = 1;
                                                continue;
                                            }
                                            $step = 13;
                                            continue;
                                        }
                                        this.shake = 1.0;
                                        this.hitIndex = (this.hitIndex + 1) | 0;
                                        need = this.clicksToEnd < 1 ? 1 : this.clicksToEnd;
                                        frac = this.hitIndex / need;
                                        this.SetProgress(frac > 1.0 ? 1.0 : frac);

                                        $enumerator.current = this.monster.StartCoroutine$1(this.monster.SmashRecover());
                                        $step = 9;
                                        return true;
                                }
                                case 9: {
                                    this.Trace("5 recovered hits=" + this.hitIndex);

                                        if (this.hitIndex >= need || this.castle.BrokenFraction >= this.endFraction) {
                                            $step = 10;
                                            continue;
                                        } 
                                        $step = 12;
                                        continue;
                                }
                                case 10: {
                                    // phá đủ -> phần còn lại sụp nốt rồi kết thúc
                                        this.castle.BreakAll(this.monT.position);
                                        if (UnityEngine.Component.op_Inequality(this.sfx, null) && this.smashClip != null) {
                                            this.sfx.PlayOneShot$1(this.smashClip, this.sfxVolume);
                                        } // phần còn lại sụp nốt
                                        this.shake = 1.0;
                                        $enumerator.current = this.StartCoroutine$1(this.EndGame());
                                        $step = 11;
                                        return true;
                                }
                                case 11: {
                                    return false;
                                }
                                case 12: {
                                    if (this.queued > 0) {
                                            this.queued = 0;
                                            click = this.queuedPoint.$clone();
                                            $step = 1;
                                            continue;
                                        }
                                        $step = 13;
                                        continue;
                                }
                                case 13: {
                                    this.busy = false;
                                        this.idleTimer = 0.0;

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterGame.Attack end.*/

            /*MonsterGame.EndGame start.*/
            EndGame: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.ended = true;
                                        this.busy = true;
                                        $enumerator.current = new UnityEngine.WaitForSeconds(0.3);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    $enumerator.current = this.monster.StartCoroutine$1(this.monster.Roar());
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    Luna.Unity.LifeCycle.GameEnded();
                                        if (UnityEngine.Component.op_Inequality(this.endCard, null)) {
                                            if (UnityEngine.MonoBehaviour.op_Inequality(this.progressFillImage, null)) {
                                                this.progressFillImage.transform.parent.gameObject.SetActive(false);
                                            }
                                            this.endCard.gameObject.SetActive(true);
                                        }
                                        this.ctaButton.gameObject.SetActive(true); // chạm bất kỳ đâu (kể cả Play Now) -> CTA

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterGame.EndGame end.*/

            /*MonsterGame.OnFootstep start.*/
            OnFootstep: function () {
                if (this.shake < 0.3) {
                    this.shake = 0.3;
                } // bước chân nặng rung nhẹ màn hình
                if (UnityEngine.Component.op_Inequality(this.sfx, null) && this.footstepClip != null) {
                    this.sfx.PlayOneShot$1(this.footstepClip, this.sfxVolume * 0.75);
                }
            },
            /*MonsterGame.OnFootstep end.*/

            /*MonsterGame.OnCTA start.*/
            OnCTA: function () {
                Luna.Unity.Playable.InstallFullGame();
            },
            /*MonsterGame.OnCTA end.*/


        }
    });
    /*MonsterGame end.*/

    /*MonsterRig start.*/
    Bridge.define("MonsterRig", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            body: null,
            head: null,
            armL: null,
            armR: null,
            legL: null,
            legR: null,
            lean: 0,
            armRaise: 0,
            armSpread: 0,
            headPitch: 0,
            crouch: 0,
            walkAmount: 0,
            walkPhase: 0,
            idleTime: 0,
            bodyR: null,
            headR: null,
            armLR: null,
            armRR: null,
            legLR: null,
            legRR: null,
            bodyP: null,
            baseScale: null,
            punch: 0,
            poseSpeed: 0,
            onFootstep: null,
            stepRate: 0
        },
        ctors: {
            init: function () {
                this.bodyR = new UnityEngine.Quaternion();
                this.headR = new UnityEngine.Quaternion();
                this.armLR = new UnityEngine.Quaternion();
                this.armRR = new UnityEngine.Quaternion();
                this.legLR = new UnityEngine.Quaternion();
                this.legRR = new UnityEngine.Quaternion();
                this.bodyP = new UnityEngine.Vector3();
                this.baseScale = new UnityEngine.Vector3();
                this.poseSpeed = 1.4;
                this.stepRate = 4.5;
            }
        },
        methods: {
            /*MonsterRig.Awake start.*/
            Awake: function () {
                this.bodyR = this.body.localRotation.$clone();
                this.bodyP = this.body.localPosition.$clone();
                this.headR = this.head.localRotation.$clone();
                this.armLR = this.armL.localRotation.$clone();
                this.armRR = this.armR.localRotation.$clone();
                this.legLR = this.legL.localRotation.$clone();
                this.legRR = this.legR.localRotation.$clone();
                this.baseScale = this.transform.localScale.$clone();
            },
            /*MonsterRig.Awake end.*/

            /*MonsterRig.LateUpdate start.*/
            LateUpdate: function () {
                var dt = UnityEngine.Time.deltaTime;
                this.idleTime += dt;
                var breathe = Math.sin(this.idleTime * 2.4);
                var swing = Math.sin(this.walkPhase) * this.walkAmount;

                this.body.localRotation = this.bodyR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( this.lean + breathe * 2.0 + this.walkAmount * 6.0, swing * 6.0, swing * 5.0 ) );
                // dồn trọng lượng: thân hạ xuống khi chân chạm đất (swing ~ 0)
                this.body.localPosition = this.bodyP.$clone().add( pc.Vec3.UP.clone().clone().scale( (breathe * 0.015 - this.crouch + (Math.abs(Math.sin(this.walkPhase)) - 0.6) * 0.06 * this.walkAmount) ) );
                this.head.localRotation = this.headR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( this.headPitch + breathe * 3.0, 0.0, 0.0 ) );
                var idleArm = breathe * 4.0;
                this.armL.localRotation = this.armLR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( -(this.armRaise + idleArm) + swing * 30.0, 0.0, -this.armSpread - 6.0 ) );
                this.armR.localRotation = this.armRR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( -(this.armRaise + idleArm) - swing * 30.0, 0.0, this.armSpread + 6.0 ) );
                this.legL.localRotation = this.legLR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( -swing * 28.0, 0.0, 0.0 ) );
                this.legR.localRotation = this.legRR.clone().mul( new pc.Quat().setFromEulerAngles_Unity( swing * 28.0, 0.0, 0.0 ) );

                if (this.punch > 0.0) {
                    this.punch -= dt * 2.5;
                    if (this.punch < 0.0) {
                        this.punch = 0.0;
                    }
                }
                this.transform.localScale = this.baseScale.$clone().clone().scale( (1.0 + Math.sin(this.punch * UnityEngine.Mathf.PI) * 0.08) );
            },
            /*MonsterRig.LateUpdate end.*/

            /*MonsterRig.Pose start.*/
            Pose: function (toLean, toArm, toSpread, toHead, toCrouch, time) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    l0,
                    a0,
                    s0,
                    h0,
                    c0,
                    t,
                    k,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    l0 = this.lean;
                                        a0 = this.armRaise;
                                        s0 = this.armSpread;
                                        h0 = this.headPitch;
                                        c0 = this.crouch;
                                        time /= UnityEngine.Mathf.Max(0.1, this.poseSpeed); // >1 = động tác nhanh hơn
                                        t = 0.0;
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( t < time ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    t += UnityEngine.Time.deltaTime;
                                        k = t / time;
                                        if (k > 1.0) {
                                            k = 1.0;
                                        }
                                        k = k * k * (3.0 - 2.0 * k);
                                        this.lean = pc.math.lerp(l0, toLean, k);
                                        this.armRaise = pc.math.lerp(a0, toArm, k);
                                        this.armSpread = pc.math.lerp(s0, toSpread, k);
                                        this.headPitch = pc.math.lerp(h0, toHead, k);
                                        this.crouch = pc.math.lerp(c0, toCrouch, k);
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 4: {

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.Pose end.*/

            /*MonsterRig.SmashDown start.*/
            SmashDown: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    // nặng nề: giơ tay chậm, gồng một nhịp rồi mới giáng xuống
                                        $enumerator.current = this.StartCoroutine$1(this.Pose(-14.0, 170.0, 12.0, -12.0, 0.0, 0.5));
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    $enumerator.current = this.StartCoroutine$1(this.Pose(-18.0, 178.0, 14.0, -16.0, -0.02, 0.18));
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    $enumerator.current = this.StartCoroutine$1(this.Pose(38.0, 55.0, 4.0, 10.0, 0.12, 0.14));
                                        $step = 3;
                                        return true;
                                }
                                case 3: {

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.SmashDown end.*/

            /*MonsterRig.SmashRecover start.*/
            SmashRecover: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    $enumerator.current = this.StartCoroutine$1(this.Pose(40.0, 50.0, 4.0, 10.0, 0.14, 0.25));
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    $enumerator.current = this.StartCoroutine$1(this.Pose(0.0, 0.0, 0.0, 0.0, 0.0, 0.5));
                                        $step = 2;
                                        return true;
                                }
                                case 2: {

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.SmashRecover end.*/

            /*MonsterRig.Roar start.*/
            Roar: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.punch = 1.0;
                                        $enumerator.current = this.StartCoroutine$1(this.Pose(-18.0, 150.0, 45.0, -25.0, 0.0, 0.3));
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.punch = 1.0;
                                        $enumerator.current = new UnityEngine.WaitForSeconds(0.6);
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    $enumerator.current = this.StartCoroutine$1(this.Pose(0.0, 0.0, 0.0, 0.0, 0.0, 0.4));
                                        $step = 3;
                                        return true;
                                }
                                case 3: {

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.Roar end.*/

            /*MonsterRig.TurnTo start.*/
            TurnTo: function (dir, turnSpeed) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    r1,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    dir.y = 0.0;
                                        if (dir.lengthSq() < 0.001) {
                                            $step = 1;
                                            continue;
                                        } 
                                        $step = 2;
                                        continue;
                                }
                                case 1: {
                                    return false;
                                }
                                case 2: {
                                    r1 = new pc.Quat().lookRotation( dir.clone().normalize(), pc.Vec3.UP.clone() );
                                    $step = 3;
                                    continue;
                                }
                                case 3: {
                                    if ( pc.Quat.angle( this.transform.rotation.$clone(), r1.$clone() ) > 0.5 ) {
                                            $step = 4;
                                            continue;
                                        } 
                                        $step = 6;
                                        continue;
                                }
                                case 4: {
                                    this.transform.rotation = pc.Quat.rotateTowards( this.transform.rotation.$clone(), r1.$clone(), turnSpeed * UnityEngine.Time.deltaTime );
                                        this.walkAmount = UnityEngine.Mathf.MoveTowards(this.walkAmount, 0.45, UnityEngine.Time.deltaTime * 2.0);
                                        this.StepPhase();
                                        $enumerator.current = null;
                                        $step = 5;
                                        return true;
                                }
                                case 5: {
                                    
                                        $step = 3;
                                        continue;
                                }
                                case 6: {
                                    this.transform.rotation = r1.$clone();

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.TurnTo end.*/

            /*MonsterRig.StepPhase start.*/
            StepPhase: function () {
                var before = Math.sin(this.walkPhase);
                this.walkPhase += UnityEngine.Time.deltaTime * this.stepRate;
                var after = Math.sin(this.walkPhase);
                if ((before < 0.0) !== (after < 0.0) && this.walkAmount > 0.3 && !Bridge.staticEquals(this.onFootstep, null)) {
                    this.onFootstep();
                }
            },
            /*MonsterRig.StepPhase end.*/

            /*MonsterRig.WalkTo start.*/
            WalkTo: function (target, lookAt, speed, turnSpeed) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    move,
                    dist,
                    travelled,
                    v,
                    dir,
                    remain,
                    want,
                    stepLen,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    move = target.$clone().sub( this.transform.position );
                                        move.y = 0.0;
                                        dist = move.length();
                                        if (dist > 0.3) {
                                            $step = 1;
                                            continue;
                                        } 
                                        $step = 7;
                                        continue;
                                }
                                case 1: {
                                    $enumerator.current = this.StartCoroutine$1(this.TurnTo(move.$clone(), turnSpeed));
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    travelled = 0.0;
                                        v = 0.0;
                                        dir = move.$clone().scale( 1.0 / ( dist ) );
                                    $step = 3;
                                    continue;
                                }
                                case 3: {
                                    if ( travelled < dist ) {
                                            $step = 4;
                                            continue;
                                        } 
                                        $step = 6;
                                        continue;
                                }
                                case 4: {
                                    remain = dist - travelled;
                                        // tăng tốc / hãm chậm như vật nặng
                                        want = remain < speed * 0.6 ? speed * 0.45 : speed;
                                        v = UnityEngine.Mathf.MoveTowards(v, want, speed * 1.2 * UnityEngine.Time.deltaTime);
                                        stepLen = v * UnityEngine.Time.deltaTime;
                                        if (stepLen > remain) {
                                            stepLen = remain;
                                        }
                                        travelled += stepLen;
                                        this.transform.position = this.transform.position.$clone().add( dir.$clone().clone().scale( stepLen ) ); // y do MonsterGame bám mặt đất
                                        this.walkAmount = UnityEngine.Mathf.MoveTowards(this.walkAmount, 1.0, UnityEngine.Time.deltaTime * 2.0);
                                        this.StepPhase();
                                        $enumerator.current = null;
                                        $step = 5;
                                        return true;
                                }
                                case 5: {
                                    
                                        $step = 3;
                                        continue;
                                }
                                case 6: {
                                    $step = 7;
                                    continue;
                                }
                                case 7: {
                                    $enumerator.current = this.StartCoroutine$1(this.TurnTo(lookAt.$clone().sub( this.transform.position ), turnSpeed));
                                        $step = 8;
                                        return true;
                                }
                                case 8: {
                                    if ( this.walkAmount > 0.0 ) {
                                            $step = 9;
                                            continue;
                                        } 
                                        $step = 11;
                                        continue;
                                }
                                case 9: {
                                    this.walkAmount = UnityEngine.Mathf.MoveTowards(this.walkAmount, 0.0, UnityEngine.Time.deltaTime * 3.0);
                                        $enumerator.current = null;
                                        $step = 10;
                                        return true;
                                }
                                case 10: {
                                    
                                        $step = 8;
                                        continue;
                                }
                                case 11: {

                                }
                                default: {
                                    return false;
                                }
                            }
                        }
                    } catch($async_e1) {
                        $async_e = System.Exception.create($async_e1);
                        throw $async_e;
                    }
                }));
                return $enumerator;
            },
            /*MonsterRig.WalkTo end.*/


        }
    });
    /*MonsterRig end.*/

    /*VoxelVillage start.*/
    Bridge.define("VoxelVillage", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                LastError: null,
                DX: null,
                DY: null,
                DZ: null,
                SHADE: null,
                FACE: null,
                SEE_THROUGH: null,
                FUV: null
            },
            ctors: {
                init: function () {
                    this.DX = System.Array.init([
                        1, 
                        -1, 
                        0, 
                        0, 
                        0, 
                        0
                    ], System.Int32);
                    this.DY = System.Array.init([
                        0, 
                        0, 
                        1, 
                        -1, 
                        0, 
                        0
                    ], System.Int32);
                    this.DZ = System.Array.init([
                        0, 
                        0, 
                        0, 
                        0, 
                        1, 
                        -1
                    ], System.Int32);
                    this.SHADE = System.Array.init([
                        0.82, 
                        0.82, 
                        1.0, 
                        0.55, 
                        0.7, 
                        0.7
                    ], System.Single);
                    this.FACE = System.Array.init([
                        System.Array.init([new pc.Vec3( 1, 0, 0 ), new pc.Vec3( 1, 1, 0 ), new pc.Vec3( 1, 1, 1 ), new pc.Vec3( 1, 0, 1 )], UnityEngine.Vector3), 
                        System.Array.init([new pc.Vec3( 0, 0, 1 ), new pc.Vec3( 0, 1, 1 ), new pc.Vec3( 0, 1, 0 ), new pc.Vec3( 0, 0, 0 )], UnityEngine.Vector3), 
                        System.Array.init([new pc.Vec3( 0, 1, 0 ), new pc.Vec3( 0, 1, 1 ), new pc.Vec3( 1, 1, 1 ), new pc.Vec3( 1, 1, 0 )], UnityEngine.Vector3), 
                        System.Array.init([new pc.Vec3( 0, 0, 1 ), new pc.Vec3( 0, 0, 0 ), new pc.Vec3( 1, 0, 0 ), new pc.Vec3( 1, 0, 1 )], UnityEngine.Vector3), 
                        System.Array.init([new pc.Vec3( 1, 0, 1 ), new pc.Vec3( 1, 1, 1 ), new pc.Vec3( 0, 1, 1 ), new pc.Vec3( 0, 0, 1 )], UnityEngine.Vector3), 
                        System.Array.init([new pc.Vec3( 0, 0, 0 ), new pc.Vec3( 0, 1, 0 ), new pc.Vec3( 1, 1, 0 ), new pc.Vec3( 1, 0, 0 )], UnityEngine.Vector3)
                    ], System.Array.type(UnityEngine.Vector3));
                    this.SEE_THROUGH = System.Array.init([
                        2, 
                        3, 
                        6, 
                        10, 
                        12, 
                        34, 
                        37, 
                        39, 
                        45, 
                        47, 
                        53, 
                        0, 
                        7, 
                        8, 
                        14, 
                        16, 
                        17, 
                        19, 
                        20, 
                        21, 
                        22, 
                        25, 
                        28, 
                        29, 
                        31, 
                        42, 
                        48, 
                        49, 
                        56
                    ], System.Int32);
                    this.FUV = System.Array.init([
                        new pc.Vec2( 0, 0 ), 
                        new pc.Vec2( 0, 1 ), 
                        new pc.Vec2( 1, 1 ), 
                        new pc.Vec2( 1, 0 )
                    ], UnityEngine.Vector2);
                }
            },
            methods: {
                /*VoxelVillage.Hash:static start.*/
                Hash: function (x, y, z) {
                    var h = (((Bridge.Int.mul(x, 374761393) + Bridge.Int.mul(y, 668265263)) | 0) + Bridge.Int.mul(z, 2147483647)) | 0;
                    h = Bridge.Int.mul((h ^ (h >> 13)), 1274126177);
                    return ((h ^ (h >> 16)) & 1023) / 1023.0;
                },
                /*VoxelVillage.Hash:static end.*/


            }
        },
        fields: {
            material: null,
            sea: 0,
            wade: 0,
            sx: 0,
            sy: 0,
            sz: 0,
            gx0: 0,
            gy0: 0,
            gz0: 0,
            cells: null,
            tiles: null,
            flags: null,
            natTop: null,
            standTop: null,
            groundStatic: null,
            water: null,
            decoCell: null,
            decoV: null,
            decoUV: null,
            decoTS: null,
            mapHalfExtents: null,
            groundHeight: 0,
            blockHeight: 0,
            breakHeight: 0,
            edgeNoise: 0,
            chunkSize: 0,
            poolSize: 0,
            debrisPerHit: 0,
            gravity: 0,
            alive: null,
            decoFirst: null,
            decoCount: null,
            cx: 0,
            cz: 0,
            chunkMesh: null,
            dirty: null,
            total: 0,
            destroyed: 0,
            dT: null,
            dF: null,
            dVel: null,
            dSpin: null,
            dLife: null,
            dScale: null,
            dOn: null,
            nextDebris: 0,
            typeCube: null,
            tileCube: null,
            inited: false,
            dataReady: false,
            vb: null,
            ub: null,
            tb: null,
            ib: null,
            hitBuf: null
        },
        props: {
            Count: {
                get: function () {
                    return this.total;
                }
            },
            BrokenFraction: {
                get: function () {
                    return this.total === 0 ? 1.0 : this.destroyed / this.total;
                }
            }
        },
        ctors: {
            init: function () {
                this.mapHalfExtents = new UnityEngine.Vector2();
                this.sea = 2.875;
                this.wade = 1.775;
                this.mapHalfExtents = new pc.Vec2( 44.0, 33.0 );
                this.groundHeight = 2.875;
                this.blockHeight = 1.5;
                this.breakHeight = 16.0;
                this.edgeNoise = 0.9;
                this.chunkSize = 8;
                this.poolSize = 260;
                this.debrisPerHit = 70;
                this.gravity = 38.0;
                this.tileCube = new (System.Collections.Generic.Dictionary$2(System.Int32,UnityEngine.Mesh)).ctor();
                this.vb = new (System.Collections.Generic.List$1(UnityEngine.Vector3)).ctor();
                this.ub = new (System.Collections.Generic.List$1(UnityEngine.Vector2)).ctor();
                this.tb = new (System.Collections.Generic.List$1(UnityEngine.Vector2)).ctor();
                this.ib = new (System.Collections.Generic.List$1(System.Int32)).ctor();
                this.hitBuf = new (System.Collections.Generic.List$1(System.Int32)).ctor();
            }
        },
        methods: {
            /*VoxelVillage.Awake start.*/
            Awake: function () {
                try {
                    this.Init();
                } catch (e) {
                    e = System.Exception.create(e);
                    VoxelVillage.LastError = "Voxel.Awake: " + (e.Message || "");
                    UnityEngine.Debug.LogError$2(VoxelVillage.LastError);
                }
            },
            /*VoxelVillage.Awake end.*/

            /*VoxelVillage.Init start.*/
            Init: function () {
                if (this.inited) {
                    return;
                }
                this.InitData();
                if (!UnityEngine.Application.isPlaying) {
                    return;
                } // trong editor chỉ cần dữ liệu để truy vấn
                this.inited = true;
                this.BuildRender();
            },
            /*VoxelVillage.Init end.*/

            /*VoxelVillage.InitData start.*/
            InitData: function () {
                if (this.dataReady) {
                    return;
                }
                this.dataReady = true;
                this.total = 0;
                this.destroyed = 0;
                var n = this.cells.length;
                this.alive = System.Array.init(n, 0, System.Byte);
                for (var i = 0; i < n; i = (i + 1) | 0) {
                    this.alive[i] = this.cells[i];
                    if (this.cells[i] !== 0) {
                        this.total = (this.total + 1) | 0;
                    }
                }
                this.decoFirst = System.Array.init(n, 0, System.Int32);
                this.decoCount = System.Array.init(n, 0, System.Int32);
                for (var i1 = 0; i1 < n; i1 = (i1 + 1) | 0) {
                    this.decoFirst[i1] = -1;
                }
                for (var t = 0; t < this.decoCell.length; t = (t + 1) | 0) {
                    var c = this.decoCell[t];
                    if (this.decoFirst[c] < 0) {
                        this.decoFirst[c] = t;
                    }
                    this.decoCount[c] = (this.decoCount[c] + 1) | 0;
                }
            },
            /*VoxelVillage.InitData end.*/

            /*VoxelVillage.BuildRender start.*/
            BuildRender: function () {
                this.cx = (Bridge.Int.div((((((this.sx + this.chunkSize) | 0) - 1) | 0)), this.chunkSize)) | 0;
                this.cz = (Bridge.Int.div((((((this.sz + this.chunkSize) | 0) - 1) | 0)), this.chunkSize)) | 0;
                this.chunkMesh = System.Array.init(Bridge.Int.mul(this.cx, this.cz), null, UnityEngine.Mesh);
                this.dirty = System.Array.init(Bridge.Int.mul(this.cx, this.cz), false, System.Boolean);
                for (var k = 0; k < Bridge.Int.mul(this.cx, this.cz); k = (k + 1) | 0) {
                    var g = new UnityEngine.GameObject.$ctor2("VoxelChunk_" + k);
                    g.transform.SetParent(this.transform, false);
                    var m = new UnityEngine.Mesh.ctor();
                    m.name = g.name;
                    m.MarkDynamic();
                    this.chunkMesh[k] = m;
                    g.AddComponent(UnityEngine.MeshFilter).sharedMesh = m;
                    g.AddComponent(UnityEngine.MeshRenderer).sharedMaterial = this.material;
                    this.dirty[k] = true;
                }
                this.RebuildDirty();
                this.BuildDebris();
            },
            /*VoxelVillage.BuildRender end.*/

            /*VoxelVillage.Idx start.*/
            Idx: function (x, y, z) {
                return ((Bridge.Int.mul((((Bridge.Int.mul(z, this.sy) + y) | 0)), this.sx) + x) | 0);
            },
            /*VoxelVillage.Idx end.*/

            /*VoxelVillage.StaticSolid start.*/
            StaticSolid: function (x, y, z) {
                if (y < 0) {
                    return true;
                }
                if (x < 0 || z < 0 || x >= this.sx || z >= this.sz || y >= this.sy) {
                    return false;
                }
                if (this.cells[this.Idx(x, y, z)] !== 0) {
                    return false;
                } // ô từng có block (đã phá hoặc còn)
                var c = (Bridge.Int.mul(z, this.sx) + x) | 0;
                if (this.water[c] !== 0) {
                    return false;
                }
                return ((((y + this.gy0) | 0) + 1) | 0) <= this.natTop[c] + 0.01;
            },
            /*VoxelVillage.StaticSolid end.*/

            /*VoxelVillage.BuildChunk start.*/
            BuildChunk: function (k) {
                var $t;
                this.vb.clear();
                this.ub.clear();
                this.tb.clear();
                this.ib.clear();
                var ccx = k % this.cx, ccz = (Bridge.Int.div(k, this.cx)) | 0;
                var x0 = Bridge.Int.mul(ccx, this.chunkSize), z0 = Bridge.Int.mul(ccz, this.chunkSize);
                var x1 = UnityEngine.Mathf.Min(((x0 + this.chunkSize) | 0), this.sx), z1 = UnityEngine.Mathf.Min(((z0 + this.chunkSize) | 0), this.sz);
                for (var z = z0; z < z1; z = (z + 1) | 0) {
                    for (var y = 0; y < this.sy; y = (y + 1) | 0) {
                        for (var x = x0; x < x1; x = (x + 1) | 0) {
                            var ci = this.Idx(x, y, z);
                            var v = this.alive[ci];
                            if (v === 0) {
                                continue;
                            }
                            if (v === 255) {
                                var f = this.decoFirst[ci];
                                if (f < 0) {
                                    continue;
                                }
                                var cnt = this.decoCount[ci];
                                for (var t = f; t < ((f + cnt) | 0); t = (t + 1) | 0) {
                                    var b = this.vb.Count;
                                    for (var q = 0; q < 3; q = (q + 1) | 0) {
                                        this.vb.add(this.decoV[((Bridge.Int.mul(t, 3) + q) | 0)].$clone());
                                        this.ub.add(this.decoUV[((Bridge.Int.mul(t, 3) + q) | 0)].$clone());
                                        this.tb.add(this.decoTS[((Bridge.Int.mul(t, 3) + q) | 0)].$clone());
                                    }
                                    this.ib.add(b);
                                    this.ib.add(((b + 1) | 0));
                                    this.ib.add(((b + 2) | 0));
                                }
                                continue;
                            }
                            var type = (v - 1) | 0;
                            var transp = this.flags[type] !== 0;
                            var o = new pc.Vec3( ((this.gx0 + x) | 0), ((this.gy0 + y) | 0), ((this.gz0 + z) | 0) );
                            for (var d = 0; d < 6; d = (d + 1) | 0) {
                                var nx = (x + VoxelVillage.DX[d]) | 0, ny = (y + VoxelVillage.DY[d]) | 0, nz = (z + VoxelVillage.DZ[d]) | 0;
                                if (nx >= 0 && ny >= 0 && nz >= 0 && nx < this.sx && ny < this.sy && nz < this.sz) {
                                    var nv = this.alive[this.Idx(nx, ny, nz)];
                                    if (nv !== 0 && nv !== 255) {
                                        var nt = (nv - 1) | 0;
                                        if (this.flags[nt] === 0) {
                                            continue;
                                        } // hàng xóm đặc
                                        if (transp && nt === type) {
                                            continue;
                                        } // kính cạnh kính
                                    }
                                }
                                if (this.StaticSolid(nx, ny, nz)) {
                                    continue;
                                }
                                var b1 = this.vb.Count;
                                var tile = this.tiles[((Bridge.Int.mul(type, 6) + d) | 0)];
                                var ts = new pc.Vec2( tile, VoxelVillage.SHADE[d] );
                                for (var q1 = 0; q1 < 4; q1 = (q1 + 1) | 0) {
                                    this.vb.add(o.$clone().add( ($t = VoxelVillage.FACE[d])[q1] ));
                                    this.ub.add(VoxelVillage.FUV[q1].$clone());
                                    this.tb.add(ts.$clone());
                                }
                                this.ib.add(b1);
                                this.ib.add(((b1 + 1) | 0));
                                this.ib.add(((b1 + 2) | 0));
                                this.ib.add(b1);
                                this.ib.add(((b1 + 2) | 0));
                                this.ib.add(((b1 + 3) | 0));
                            }
                        }
                    }
                }
                var m = this.chunkMesh[k];
                m.Clear();
                m.vertices = this.vb.ToArray();
                m.uv = this.ub.ToArray();
                m.uv2 = this.tb.ToArray();
                m.triangles = this.ib.ToArray();
                m.RecalculateBounds();
            },
            /*VoxelVillage.BuildChunk end.*/

            /*VoxelVillage.RebuildDirty start.*/
            RebuildDirty: function () {
                for (var k = 0; k < this.dirty.length; k = (k + 1) | 0) {
                    if (!this.dirty[k]) {
                        continue;
                    }
                    this.dirty[k] = false;
                    this.BuildChunk(k);
                }
            },
            /*VoxelVillage.RebuildDirty end.*/

            /*VoxelVillage.MarkDirty start.*/
            MarkDirty: function (x, z) {
                var a = (Bridge.Int.div(x, this.chunkSize)) | 0, b = (Bridge.Int.div(z, this.chunkSize)) | 0;
                this.dirty[((Bridge.Int.mul(b, this.cx) + a) | 0)] = true;
                // block ở mép chunk làm lộ mặt của chunk bên cạnh
                if (x % this.chunkSize === 0 && a > 0) {
                    this.dirty[((((Bridge.Int.mul(b, this.cx) + a) | 0) - 1) | 0)] = true;
                }
                if (x % this.chunkSize === ((this.chunkSize - 1) | 0) && a < ((this.cx - 1) | 0)) {
                    this.dirty[((((Bridge.Int.mul(b, this.cx) + a) | 0) + 1) | 0)] = true;
                }
                if (z % this.chunkSize === 0 && b > 0) {
                    this.dirty[((Bridge.Int.mul((((b - 1) | 0)), this.cx) + a) | 0)] = true;
                }
                if (z % this.chunkSize === ((this.chunkSize - 1) | 0) && b < ((this.cz - 1) | 0)) {
                    this.dirty[((Bridge.Int.mul((((b + 1) | 0)), this.cx) + a) | 0)] = true;
                }
            },
            /*VoxelVillage.MarkDirty end.*/

            /*VoxelVillage.LocalCol start.*/
            LocalCol: function (world, x, z, l) {
                var s = this.transform.lossyScale.x;
                l.v = (world.$clone().sub( this.transform.position )).scale( 1.0 / ( s ) );
                x.v = (Math.floor(l.v.x) - this.gx0) | 0;
                z.v = (Math.floor(l.v.z) - this.gz0) | 0;
                return x.v >= 0 && z.v >= 0 && x.v < this.sx && z.v < this.sz;
            },
            /*VoxelVillage.LocalCol end.*/

            /*VoxelVillage.StackTop start.*/
            StackTop: function (x, z) {
                var c = (Bridge.Int.mul(z, this.sx) + x) | 0;
                var h = this.groundStatic[c];
                if (this.water[c] !== 0 && h < this.standTop[c]) {
                    h = this.standTop[c];
                }
                for (var y = 0; y < this.sy; y = (y + 1) | 0) {
                    var yb = (y + this.gy0) | 0;
                    if (yb + 0.01 < h - 1.0) {
                        continue;
                    }
                    if (yb > h + 0.01) {
                        break;
                    }
                    var v = this.alive[this.Idx(x, y, z)];
                    var solid = (v !== 0) || this.StaticSolid(x, y, z);
                    if (solid) {
                        h = UnityEngine.Mathf.Max(h, yb + 1.0);
                    }
                }
                return h;
            },
            /*VoxelVillage.StackTop end.*/

            /*VoxelVillage.TopAlive start.*/
            TopAlive: function (x, z) {
                for (var y = (this.sy - 1) | 0; y >= 0; y = (y - 1) | 0) {
                    if (this.alive[this.Idx(x, y, z)] !== 0) {
                        return y;
                    }
                }
                return -1;
            },
            /*VoxelVillage.TopAlive end.*/

            /*VoxelVillage.StandHeightAt start.*/
            StandHeightAt: function (world) {
                if (!this.inited) {
                    this.Init();
                }
                var x = { }, z = { };
                var l = { v : new UnityEngine.Vector3() };
                var s = this.transform.lossyScale.x;
                if (!this.LocalCol(world, x, z, l)) {
                    return this.transform.position.y + this.sea * s;
                }
                return this.transform.position.y + this.StackTop(x.v, z.v) * s;
            },
            /*VoxelVillage.StandHeightAt end.*/

            /*VoxelVillage.HeightAt start.*/
            HeightAt: function (world) {
                if (!this.inited) {
                    this.Init();
                }
                var x = { }, z = { };
                var l = { v : new UnityEngine.Vector3() };
                var s = this.transform.lossyScale.x;
                if (!this.LocalCol(world, x, z, l)) {
                    return this.transform.position.y + this.sea * s;
                }
                var h = this.StackTop(x.v, z.v);
                var t = this.TopAlive(x.v, z.v);
                if (t >= 0 && ((((t + this.gy0) | 0) + 1) | 0) > h) {
                    h = (((t + this.gy0) | 0) + 1) | 0;
                }
                return this.transform.position.y + h * s;
            },
            /*VoxelVillage.HeightAt end.*/

            /*VoxelVillage.RegionAt start.*/
            RegionAt: function (world) {
                if (!this.inited) {
                    this.Init();
                }
                var x = { }, z = { };
                var l = { v : new UnityEngine.Vector3() };
                if (!this.LocalCol(world, x, z, l)) {
                    return -1;
                }
                var c = (Bridge.Int.mul(z.v, this.sx) + x.v) | 0;
                var t = this.TopAlive(x.v, z.v);
                if (t < 0) {
                    return -1;
                }
                return ((((t + this.gy0) | 0) + 1) | 0) > this.standTop[c] + this.blockHeight ? c : -1;
            },
            /*VoxelVillage.RegionAt end.*/

            /*VoxelVillage.NearestStructure start.*/
            NearestStructure: function (world) {
                return this.NearestStructure$1(world, this.blockHeight);
            },
            /*VoxelVillage.NearestStructure end.*/

            /*VoxelVillage.NearestStructure$1 start.*/
            NearestStructure$1: function (world, minHeight) {
                if (!this.inited) {
                    this.Init();
                }
                var bx = { }, bz = { };
                var l = { v : new UnityEngine.Vector3() };
                this.LocalCol(world, bx, bz, l);
                var best = 3.40282347E+38;
                var res = this.transform.position.$clone();
                var s = this.transform.lossyScale.x;
                for (var z = 0; z < this.sz; z = (z + 1) | 0) {
                    for (var x = 0; x < this.sx; x = (x + 1) | 0) {
                        var c = (Bridge.Int.mul(z, this.sx) + x) | 0;
                        var t = this.TopAlive(x, z);
                        if (t < 0 || ((((t + this.gy0) | 0) + 1) | 0) <= this.standTop[c] + minHeight) {
                            continue;
                        }
                        var d = (Bridge.Int.mul((((x - bx.v) | 0)), (((x - bx.v) | 0))) + Bridge.Int.mul((((z - bz.v) | 0)), (((z - bz.v) | 0)))) | 0;
                        if (d < best) {
                            best = d;
                            res = this.transform.position.$clone().add( new pc.Vec3( ((this.gx0 + x) | 0) + 0.5, this.standTop[c], ((this.gz0 + z) | 0) + 0.5 ).clone().scale( s ) );
                        }
                    }
                }
                return res.$clone();
            },
            /*VoxelVillage.NearestStructure$1 end.*/

            /*VoxelVillage.BreakArea start.*/
            BreakArea: function (center, radius, from, forward) {
                if (!this.inited) {
                    this.Init();
                }
                var s = this.transform.lossyScale.x;
                var lc = (center.$clone().sub( this.transform.position )).scale( 1.0 / ( s ) );
                var lf = (from.$clone().sub( this.transform.position )).scale( 1.0 / ( s ) );
                var r = radius / s;
                forward.y = 0.0;
                var xa = (Math.floor(lc.x - r - 1) - this.gx0) | 0, xb = (Math.floor(lc.x + r + 1) - this.gx0) | 0;
                var za = (Math.floor(lc.z - r - 1) - this.gz0) | 0, zb = (Math.floor(lc.z + r + 1) - this.gz0) | 0;
                if (xa < 0) {
                    xa = 0;
                }
                if (za < 0) {
                    za = 0;
                }
                if (xb >= this.sx) {
                    xb = (this.sx - 1) | 0;
                }
                if (zb >= this.sz) {
                    zb = (this.sz - 1) | 0;
                }
                var count = 0;
                this.hitBuf.clear();
                for (var z = za; z <= zb; z = (z + 1) | 0) {
                    for (var x = xa; x <= xb; x = (x + 1) | 0) {
                        var px = ((this.gx0 + x) | 0) + 0.5, pz = ((this.gz0 + z) | 0) + 0.5;
                        var dx = px - lc.x, dz = pz - lc.z;
                        var ddx = px - lf.x, ddz = pz - lf.z;
                        if (ddx * forward.x + ddz * forward.z < -1.5) {
                            continue;
                        } // không phá sau lưng
                        var maxH = this.standTop[((Bridge.Int.mul(z, this.sx) + x) | 0)] + this.breakHeight;
                        for (var y = 0; y < this.sy; y = (y + 1) | 0) {
                            var ci = this.Idx(x, y, z);
                            if (this.alive[ci] === 0) {
                                continue;
                            }
                            if (((y + this.gy0) | 0) > maxH) {
                                continue;
                            }
                            if (((((y + this.gy0) | 0) + 1) | 0) <= this.natTop[((Bridge.Int.mul(z, this.sx) + x) | 0)] - 0.01) {
                                continue;
                            } // giữ móng dưới mặt đất
                            var rr = r + (VoxelVillage.Hash(x, y, z) - 0.5) * 2.0 * this.edgeNoise;
                            if (dx * dx + dz * dz > rr * rr) {
                                continue;
                            }
                            this.hitBuf.add(ci);
                        }
                    }
                }
                for (var i = 0; i < this.hitBuf.Count; i = (i + 1) | 0) {
                    count = (count + (this.Remove(this.hitBuf.getItem(i)))) | 0;
                }
                this.SpawnDebris(this.hitBuf, lf.$clone(), this.debrisPerHit);
                this.RebuildDirty();
                return count;
            },
            /*VoxelVillage.BreakArea end.*/

            /*VoxelVillage.BreakAll start.*/
            BreakAll: function (from) {
                if (!this.inited) {
                    this.Init();
                }
                var s = this.transform.lossyScale.x;
                var lf = (from.$clone().sub( this.transform.position )).scale( 1.0 / ( s ) );
                this.hitBuf.clear();
                var near = new (System.Collections.Generic.List$1(System.Int32)).ctor();
                for (var i = 0; i < this.alive.length; i = (i + 1) | 0) {
                    if (this.alive[i] === 0) {
                        continue;
                    }
                    var x = i % this.sx, z = (Bridge.Int.div(i, (Bridge.Int.mul(this.sx, this.sy)))) | 0, y = (((Bridge.Int.div(i, this.sx)) | 0)) % this.sy;
                    if (((((y + this.gy0) | 0) + 1) | 0) <= this.natTop[((Bridge.Int.mul(z, this.sx) + x) | 0)] - 0.01) {
                        continue;
                    } // giữ móng dưới mặt đất
                    this.hitBuf.add(i);
                    var dx = ((this.gx0 + x) | 0) - lf.x, dz = ((this.gz0 + z) | 0) - lf.z;
                    if (dx * dx + dz * dz < 900.0) {
                        near.add(i);
                    }
                }
                for (var i1 = 0; i1 < this.hitBuf.Count; i1 = (i1 + 1) | 0) {
                    this.Remove(this.hitBuf.getItem(i1));
                }
                this.SpawnDebris(near, lf.$clone(), this.poolSize);
                this.RebuildDirty();
            },
            /*VoxelVillage.BreakAll end.*/

            /*VoxelVillage.Remove start.*/
            Remove: function (ci) {
                if (this.alive[ci] === 0) {
                    return 0;
                }
                this.alive[ci] = 0;
                this.destroyed = (this.destroyed + 1) | 0;
                var x = ci % this.sx, z = (Bridge.Int.div(ci, (Bridge.Int.mul(this.sx, this.sy)))) | 0;
                this.MarkDirty(x, z);
                return 1;
            },
            /*VoxelVillage.Remove end.*/

            /*VoxelVillage.CubeMesh start.*/
            CubeMesh: function (t0, t1, t2, t3, t4, t5) {
                var $t;
                var tl = System.Array.init([
                    t0, 
                    t1, 
                    t2, 
                    t3, 
                    t4, 
                    t5
                ], System.Int32);
                var v = System.Array.init(24, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                var u = System.Array.init(24, function (){
                    return new UnityEngine.Vector2();
                }, UnityEngine.Vector2);
                var ts = System.Array.init(24, function (){
                    return new UnityEngine.Vector2();
                }, UnityEngine.Vector2);
                var tri = System.Array.init(36, 0, System.Int32);
                for (var d = 0; d < 6; d = (d + 1) | 0) {
                    for (var q = 0; q < 4; q = (q + 1) | 0) {
                        v[((Bridge.Int.mul(d, 4) + q) | 0)] = ($t = VoxelVillage.FACE[d])[q].$clone().sub( new pc.Vec3( 0.5, 0.5, 0.5 ) );
                        u[((Bridge.Int.mul(d, 4) + q) | 0)] = VoxelVillage.FUV[q].$clone();
                        ts[((Bridge.Int.mul(d, 4) + q) | 0)] = new pc.Vec2( tl[d], VoxelVillage.SHADE[d] );
                    }
                    var b = Bridge.Int.mul(d, 4);
                    tri[Bridge.Int.mul(d, 6)] = b;
                    tri[((Bridge.Int.mul(d, 6) + 1) | 0)] = (b + 1) | 0;
                    tri[((Bridge.Int.mul(d, 6) + 2) | 0)] = (b + 2) | 0;
                    tri[((Bridge.Int.mul(d, 6) + 3) | 0)] = b;
                    tri[((Bridge.Int.mul(d, 6) + 4) | 0)] = (b + 2) | 0;
                    tri[((Bridge.Int.mul(d, 6) + 5) | 0)] = (b + 3) | 0;
                }
                var m = new UnityEngine.Mesh.ctor();
                m.vertices = v;
                m.uv = u;
                m.uv2 = ts;
                m.triangles = tri;
                m.RecalculateBounds();
                return m;
            },
            /*VoxelVillage.CubeMesh end.*/

            /*VoxelVillage.BuildDebris start.*/
            BuildDebris: function () {
                var types = this.flags.length;
                this.typeCube = System.Array.init(types, null, UnityEngine.Mesh);
                for (var t = 0; t < types; t = (t + 1) | 0) {
                    this.typeCube[t] = this.CubeMesh(this.tiles[Bridge.Int.mul(t, 6)], this.tiles[((Bridge.Int.mul(t, 6) + 1) | 0)], this.tiles[((Bridge.Int.mul(t, 6) + 2) | 0)], this.tiles[((Bridge.Int.mul(t, 6) + 3) | 0)], this.tiles[((Bridge.Int.mul(t, 6) + 4) | 0)], this.tiles[((Bridge.Int.mul(t, 6) + 5) | 0)]);
                }
                this.dT = System.Array.init(this.poolSize, null, UnityEngine.Transform);
                this.dF = System.Array.init(this.poolSize, null, UnityEngine.MeshFilter);
                this.dVel = System.Array.init(this.poolSize, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                this.dSpin = System.Array.init(this.poolSize, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                this.dLife = System.Array.init(this.poolSize, 0, System.Single);
                this.dScale = System.Array.init(this.poolSize, 0, System.Single);
                this.dOn = System.Array.init(this.poolSize, false, System.Boolean);
                for (var i = 0; i < this.poolSize; i = (i + 1) | 0) {
                    var g = new UnityEngine.GameObject.$ctor2("Debris");
                    g.transform.SetParent(this.transform, false);
                    this.dF[i] = g.AddComponent(UnityEngine.MeshFilter);
                    g.AddComponent(UnityEngine.MeshRenderer).sharedMaterial = this.material;
                    this.dT[i] = g.transform;
                    g.SetActive(false);
                }
            },
            /*VoxelVillage.BuildDebris end.*/

            /*VoxelVillage.DebrisMeshFor start.*/
            DebrisMeshFor: function (ci) {
                var v = this.cells[ci];
                if (v !== 255) {
                    return this.typeCube[((v - 1) | 0)];
                }
                var f = this.decoFirst[ci];
                var tile = f >= 0 ? Bridge.Int.clip32(this.decoTS[Bridge.Int.mul(f, 3)].x) : 13;
                if (System.Array.indexOfT(VoxelVillage.SEE_THROUGH, tile) >= 0) {
                    tile = 13;
                } // đuốc/cửa/kính/thang -> mảnh gỗ
                var m = { };
                if (!this.tileCube.tryGetValue(tile, m)) {
                    m.v = this.CubeMesh(tile, tile, tile, tile, tile, tile);
                    this.tileCube.setItem(tile, m.v);
                }
                return m.v;
            },
            /*VoxelVillage.DebrisMeshFor end.*/

            /*VoxelVillage.SpawnDebris start.*/
            SpawnDebris: function (list, lfrom, maxCount) {
                if (this.dT == null || list.Count === 0) {
                    return;
                }
                var s = this.transform.lossyScale.x;
                var n = list.Count < maxCount ? list.Count : maxCount;
                for (var k = 0; k < n; k = (k + 1) | 0) {
                    var ci = list.Count <= maxCount ? list.getItem(k) : list.getItem(UnityEngine.Random.Range(0, list.Count));
                    var x = ci % this.sx, y = (((Bridge.Int.div(ci, this.sx)) | 0)) % this.sy, z = (Bridge.Int.div(ci, (Bridge.Int.mul(this.sx, this.sy)))) | 0;
                    var lp = new pc.Vec3( ((this.gx0 + x) | 0) + 0.5, ((this.gy0 + y) | 0) + 0.5, ((this.gz0 + z) | 0) + 0.5 );
                    var i = this.nextDebris;
                    this.nextDebris = (((this.nextDebris + 1) | 0)) % this.poolSize;
                    var dir = lp.$clone().sub( lfrom );
                    dir.y = 0.0;
                    if (dir.lengthSq() < 0.01) {
                        dir = new pc.Vec3( 0, 0, 1 );
                    }
                    dir.normalize();
                    dir = new pc.Quat().setFromEulerAngles_Unity( 0.0, UnityEngine.Random.Range$1(-55.0, 55.0), 0.0 ).transformVector( dir );
                    this.dVel[i] = (dir.$clone().clone().scale( UnityEngine.Random.Range$1(5.0, 16.0) ).add( pc.Vec3.UP.clone().clone().scale( UnityEngine.Random.Range$1(6.0, 17.0) ) )).clone().scale( s );
                    this.dSpin[i] = new pc.Vec3( UnityEngine.Random.Range$1(-420.0, 420.0), UnityEngine.Random.Range$1(-420.0, 420.0), UnityEngine.Random.Range$1(-420.0, 420.0) );
                    this.dLife[i] = UnityEngine.Random.Range$1(-0.4, 0.0);
                    this.dScale[i] = (UnityEngine.Random.value < 0.75 ? UnityEngine.Random.Range$1(0.8, 1.0) : UnityEngine.Random.Range$1(0.35, 0.55)) * s; // block nguyên + mảnh nhỏ
                    this.dT[i].position = this.transform.position.$clone().add( lp.$clone().clone().scale( s ) );
                    this.dT[i].rotation = new pc.Quat().setFromEulerAngles_Unity( UnityEngine.Random.Range$1(0.0, 30.0), UnityEngine.Random.Range$1(0.0, 360.0), UnityEngine.Random.Range$1(0.0, 30.0) );
                    this.dT[i].localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( this.dScale[i] ).scale( 1.0 / ( s ) );
                    this.dF[i].sharedMesh = this.DebrisMeshFor(ci);
                    this.dOn[i] = true;
                    this.dT[i].gameObject.SetActive(true);
                }
            },
            /*VoxelVillage.SpawnDebris end.*/

            /*VoxelVillage.Update start.*/
            Update: function () {
                if (this.dOn == null) {
                    return;
                }
                try {
                    var dt = UnityEngine.Time.deltaTime;
                    var s = this.transform.lossyScale.x;
                    var inv = 1.0 / s;
                    for (var i = 0; i < this.poolSize; i = (i + 1) | 0) {
                        if (!this.dOn[i]) {
                            continue;
                        }
                        this.dLife[i] += dt;
                        var v = this.dVel[i].$clone();
                        v.y -= this.gravity * s * dt;
                        var p = this.dT[i].position.$clone().add( v.$clone().clone().scale( dt ) );
                        var half = this.dScale[i] * 0.5;
                        var floorY = this.HeightAt(p);
                        if (p.y < floorY + half) {
                            p.y = floorY + half;
                            if (v.y < 0.0) {
                                v.y = -v.y * 0.25;
                            }
                            v.x *= 0.55;
                            v.z *= 0.55;
                            this.dSpin[i] = this.dSpin[i].$clone().clone().scale( 0.4 );
                        }
                        this.dVel[i] = v.$clone();
                        this.dT[i].position = p.$clone();
                        this.dT[i].Rotate$2(this.dSpin[i].$clone().clone().scale( dt ), UnityEngine.Space.World);
                        if (this.dLife[i] > 2.4) {
                            var k = 1.0 - (this.dLife[i] - 2.4) / 0.5;
                            if (k <= 0.0) {
                                this.dOn[i] = false;
                                this.dT[i].gameObject.SetActive(false);
                                continue;
                            }
                            this.dT[i].localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( this.dScale[i] ).clone().scale( k ).clone().scale( inv );
                        }
                    }
                } catch (e) {
                    e = System.Exception.create(e);
                    if (VoxelVillage.LastError == null) {
                        UnityEngine.Debug.LogError$2("Voxel.Update: " + (e.Message || ""));
                    }
                    VoxelVillage.LastError = "Voxel.Update: " + (e.Message || "");
                }
            },
            /*VoxelVillage.Update end.*/


        },
        overloads: {
            "NearestStructure(Vector3, float)": "NearestStructure$1"
        }
    });
    /*VoxelVillage end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","UnityEngine","System.Collections","UnityEngine.UI","System.Collections.Generic"];

    /*EndCardLayout start.*/
    $m("EndCardLayout", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Layout","t":8,"sn":"Layout","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"OnRectTransformDimensionsChange","t":8,"sn":"OnRectTransformDimensionsChange","rt":$n[0].Void},{"a":1,"n":"Place","is":true,"t":8,"pi":[{"n":"r","pt":$n[1].RectTransform,"ps":0},{"n":"x","pt":$n[0].Single,"ps":1},{"n":"y","pt":$n[0].Single,"ps":2}],"sn":"Place","rt":$n[0].Void,"p":[$n[1].RectTransform,$n[0].Single,$n[0].Single]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"LandscapeSize","is":true,"t":4,"rt":$n[1].Vector2,"sn":"LandscapeSize","ro":true},{"a":1,"n":"PortraitSize","is":true,"t":4,"rt":$n[1].Vector2,"sn":"PortraitSize","ro":true},{"a":2,"n":"card","t":4,"rt":$n[1].RectTransform,"sn":"card"},{"a":2,"n":"content","t":4,"rt":$n[1].RectTransform,"sn":"content"},{"a":2,"n":"playNow","t":4,"rt":$n[1].RectTransform,"sn":"playNow"},{"a":1,"n":"startTime","t":4,"rt":$n[0].Single,"sn":"startTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"title","t":4,"rt":$n[1].RectTransform,"sn":"title"},{"a":2,"n":"titleShadow","t":4,"rt":$n[1].RectTransform,"sn":"titleShadow"}]}; }, $n);
    /*EndCardLayout end.*/

    /*MonsterGame start.*/
    $m("MonsterGame", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Attack","t":8,"pi":[{"n":"click","pt":$n[1].Vector3,"ps":0}],"sn":"Attack","rt":$n[2].IEnumerator,"p":[$n[1].Vector3]},{"a":1,"n":"Blocked","t":8,"pi":[{"n":"from","pt":$n[1].Vector3,"ps":0},{"n":"to","pt":$n[1].Vector3,"ps":1}],"sn":"Blocked","rt":$n[0].Boolean,"p":[$n[1].Vector3,$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"CamPos","t":8,"pi":[{"n":"yaw","pt":$n[0].Single,"ps":0},{"n":"mp","pt":$n[1].Vector3,"ps":1},{"n":"mul","pt":$n[0].Single,"ps":2}],"sn":"CamPos","rt":$n[1].Vector3,"p":[$n[0].Single,$n[1].Vector3,$n[0].Single]},{"a":1,"n":"ChooseStand","t":8,"pi":[{"n":"target","pt":$n[1].Vector3,"ps":0}],"sn":"ChooseStand","rt":$n[1].Vector3,"p":[$n[1].Vector3]},{"a":1,"n":"ClampInMap","t":8,"pi":[{"n":"p","pt":$n[1].Vector3,"ps":0}],"sn":"ClampInMap","rt":$n[1].Vector3,"p":[$n[1].Vector3]},{"a":1,"n":"EndGame","t":8,"sn":"EndGame","rt":$n[2].IEnumerator},{"a":1,"n":"FootHeight","t":8,"pi":[{"n":"p","pt":$n[1].Vector3,"ps":0}],"sn":"FootHeight","rt":$n[0].Single,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"InMap","t":8,"pi":[{"n":"p","pt":$n[1].Vector3,"ps":0}],"sn":"InMap","rt":$n[0].Boolean,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"OnCTA","t":8,"sn":"OnCTA","rt":$n[0].Void},{"a":1,"n":"OnFootstep","t":8,"sn":"OnFootstep","rt":$n[0].Void},{"a":1,"n":"OnTap","t":8,"sn":"OnTap","rt":$n[0].Void},{"a":2,"n":"OnTapAt","t":8,"pi":[{"n":"point","pt":$n[1].Vector3,"ps":0}],"sn":"OnTapAt","rt":$n[0].Void,"p":[$n[1].Vector3]},{"a":1,"n":"PickPoint","t":8,"pi":[{"n":"screenPos","pt":$n[1].Vector3,"ps":0}],"sn":"PickPoint","rt":$n[1].Vector3,"p":[$n[1].Vector3]},{"a":1,"n":"RaiseNeeded","t":8,"pi":[{"n":"p","pt":$n[1].Vector3,"ps":0},{"n":"seeTo","pt":$n[1].Vector3,"ps":1}],"sn":"RaiseNeeded","rt":$n[0].Int32,"p":[$n[1].Vector3,$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"SetProgress","t":8,"pi":[{"n":"v","pt":$n[0].Single,"ps":0}],"sn":"SetProgress","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"ShowError","t":8,"pi":[{"n":"where","pt":$n[0].String,"ps":0},{"n":"e","pt":$n[0].Exception,"ps":1}],"sn":"ShowError","rt":$n[0].Void,"p":[$n[0].String,$n[0].Exception]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Trace","t":8,"pi":[{"n":"step","pt":$n[0].String,"ps":0}],"sn":"Trace","rt":$n[0].Void,"p":[$n[0].String]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"UpdateCamera","t":8,"pi":[{"n":"lerp","pt":$n[0].Single,"ps":0}],"sn":"UpdateCamera","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"UpdateHand","t":8,"sn":"UpdateHand","rt":$n[0].Void},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("BGM", 1, "Default")],"a":2,"n":"bgmClip","t":4,"rt":$n[1].AudioClip,"sn":"bgmClip"},{"a":2,"n":"bgmSource","t":4,"rt":$n[1].AudioSource,"sn":"bgmSource"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("BGM volume", 2, "Default", false, null)],"a":2,"n":"bgmVolume","t":4,"rt":$n[0].Single,"sn":"bgmVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"busy","t":4,"rt":$n[0].Boolean,"sn":"busy","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"cam","t":4,"rt":$n[1].Camera,"sn":"cam"},{"a":2,"n":"camClearance","t":4,"rt":$n[0].Single,"sn":"camClearance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"camDir","t":4,"rt":$n[1].Vector3,"sn":"camDir"},{"a":2,"n":"camDistance","t":4,"rt":$n[0].Single,"sn":"camDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"camHeight","t":4,"rt":$n[0].Single,"sn":"camHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"camT","t":4,"rt":$n[1].Transform,"sn":"camT"},{"a":1,"n":"camYaw","t":4,"rt":$n[0].Single,"sn":"camYaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"camYawInit","t":4,"rt":$n[0].Boolean,"sn":"camYawInit","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"camYawSpeed","t":4,"rt":$n[0].Single,"sn":"camYawSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"canvasRect","t":4,"rt":$n[1].RectTransform,"sn":"canvasRect"},{"a":2,"n":"castle","t":4,"rt":VoxelVillage,"sn":"castle"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Clicks to end", 0, "Default", false, "S\u1ed1 l\u1ea7n \u0111\u1eadp (click) \u0111\u1ec3 ph\u00e1 xong v\u00e0 hi\u1ec7n end card")],"a":2,"n":"clicksToEnd","t":4,"rt":$n[0].Int32,"sn":"clicksToEnd","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"ctaButton","t":4,"rt":$n[3].Button,"sn":"ctaButton"},{"a":2,"n":"debugText","t":4,"rt":$n[3].Text,"sn":"debugText"},{"a":2,"n":"debugTrace","t":4,"rt":$n[0].Boolean,"sn":"debugTrace","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"endCard","t":4,"rt":$n[1].RectTransform,"sn":"endCard"},{"a":2,"n":"endContent","t":4,"rt":$n[1].RectTransform,"sn":"endContent"},{"a":2,"n":"endFraction","t":4,"rt":$n[0].Single,"sn":"endFraction","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"ended","t":4,"rt":$n[0].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"errorText","t":4,"rt":$n[0].String,"sn":"errorText"},{"a":2,"n":"fitMargin","t":4,"rt":$n[0].Single,"sn":"fitMargin","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"followDist","t":4,"rt":$n[0].Single,"sn":"followDist","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"followHeight","t":4,"rt":$n[0].Single,"sn":"followHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"footRadius","t":4,"rt":$n[0].Single,"sn":"footRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"footstepClip","t":4,"rt":$n[1].AudioClip,"sn":"footstepClip"},{"a":1,"n":"hitIndex","t":4,"rt":$n[0].Int32,"sn":"hitIndex","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"idleHintDelay","t":4,"rt":$n[0].Single,"sn":"idleHintDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"idleTimer","t":4,"rt":$n[0].Single,"sn":"idleTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"impactDist","t":4,"rt":$n[0].Single,"sn":"impactDist","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"intactRadius","t":4,"rt":$n[0].Single,"sn":"intactRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"introDone","t":4,"rt":$n[0].Boolean,"sn":"introDone","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"introDuration","t":4,"rt":$n[0].Single,"sn":"introDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"introHold","t":4,"rt":$n[0].Single,"sn":"introHold","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"introRadius","t":4,"rt":$n[0].Single,"sn":"introRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"introSpeed","t":4,"rt":$n[0].Single,"sn":"introSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"introT","t":4,"rt":$n[0].Single,"sn":"introT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"lookAhead","t":4,"rt":$n[0].Single,"sn":"lookAhead","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"lookHeight","t":4,"rt":$n[0].Single,"sn":"lookHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"mapMargin","t":4,"rt":$n[0].Single,"sn":"mapMargin","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"mapRadius","t":4,"rt":$n[0].Single,"sn":"mapRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"monT","t":4,"rt":$n[1].Transform,"sn":"monT"},{"a":2,"n":"monster","t":4,"rt":MonsterRig,"sn":"monster"},{"a":2,"n":"playNow","t":4,"rt":$n[1].RectTransform,"sn":"playNow"},{"a":2,"n":"portraitDistanceMul","t":4,"rt":$n[0].Single,"sn":"portraitDistanceMul","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"progress","t":4,"rt":$n[0].Single,"sn":"progress","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"progressFill","t":4,"rt":$n[1].RectTransform,"sn":"progressFill"},{"a":2,"n":"progressFillImage","t":4,"rt":$n[3].Image,"sn":"progressFillImage"},{"a":1,"n":"progressShown","t":4,"rt":$n[0].Single,"sn":"progressShown","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"queued","t":4,"rt":$n[0].Int32,"sn":"queued","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"queuedPoint","t":4,"rt":$n[1].Vector3,"sn":"queuedPoint"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Monster reach (world)", 4, "Default", false, null)],"a":2,"n":"reach","t":4,"rt":$n[0].Single,"sn":"reach","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"sfx","t":4,"rt":$n[1].AudioSource,"sn":"sfx"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("SFX volume", 3, "Default", false, null)],"a":2,"n":"sfxVolume","t":4,"rt":$n[0].Single,"sn":"sfxVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"shake","t":4,"rt":$n[0].Single,"sn":"shake","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"sideAngle","t":4,"rt":$n[0].Single,"sn":"sideAngle","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"sideCur","t":4,"rt":$n[0].Single,"sn":"sideCur","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"sideInit","t":4,"rt":$n[0].Boolean,"sn":"sideInit","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"sideTimer","t":4,"rt":$n[0].Single,"sn":"sideTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"smashClip","t":4,"rt":$n[1].AudioClip,"sn":"smashClip"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Smash radius", 7, "Default", false, null)],"a":2,"n":"smashRadius","t":4,"rt":$n[0].Single,"sn":"smashRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"started","t":4,"rt":$n[0].Boolean,"sn":"started","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"turnSpeed","t":4,"rt":$n[0].Single,"sn":"turnSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"tutorial","t":4,"rt":$n[1].RectTransform,"sn":"tutorial"},{"a":2,"n":"tutorialHand","t":4,"rt":$n[1].RectTransform,"sn":"tutorialHand"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Monster walk speed", 5, "Default", false, null)],"a":2,"n":"walkSpeed","t":4,"rt":$n[0].Single,"sn":"walkSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*MonsterGame end.*/

    /*MonsterRig start.*/
    $m("MonsterRig", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"Pose","t":8,"pi":[{"n":"toLean","pt":$n[0].Single,"ps":0},{"n":"toArm","pt":$n[0].Single,"ps":1},{"n":"toSpread","pt":$n[0].Single,"ps":2},{"n":"toHead","pt":$n[0].Single,"ps":3},{"n":"toCrouch","pt":$n[0].Single,"ps":4},{"n":"time","pt":$n[0].Single,"ps":5}],"sn":"Pose","rt":$n[2].IEnumerator,"p":[$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single]},{"a":2,"n":"Roar","t":8,"sn":"Roar","rt":$n[2].IEnumerator},{"a":2,"n":"SmashDown","t":8,"sn":"SmashDown","rt":$n[2].IEnumerator},{"a":2,"n":"SmashRecover","t":8,"sn":"SmashRecover","rt":$n[2].IEnumerator},{"a":1,"n":"StepPhase","t":8,"sn":"StepPhase","rt":$n[0].Void},{"a":1,"n":"TurnTo","t":8,"pi":[{"n":"dir","pt":$n[1].Vector3,"ps":0},{"n":"turnSpeed","pt":$n[0].Single,"ps":1}],"sn":"TurnTo","rt":$n[2].IEnumerator,"p":[$n[1].Vector3,$n[0].Single]},{"a":2,"n":"WalkTo","t":8,"pi":[{"n":"target","pt":$n[1].Vector3,"ps":0},{"n":"lookAt","pt":$n[1].Vector3,"ps":1},{"n":"speed","pt":$n[0].Single,"ps":2},{"n":"turnSpeed","pt":$n[0].Single,"ps":3}],"sn":"WalkTo","rt":$n[2].IEnumerator,"p":[$n[1].Vector3,$n[1].Vector3,$n[0].Single,$n[0].Single]},{"a":2,"n":"armL","t":4,"rt":$n[1].Transform,"sn":"armL"},{"a":1,"n":"armLR","t":4,"rt":$n[1].Quaternion,"sn":"armLR"},{"a":2,"n":"armR","t":4,"rt":$n[1].Transform,"sn":"armR"},{"a":1,"n":"armRR","t":4,"rt":$n[1].Quaternion,"sn":"armRR"},{"a":1,"n":"armRaise","t":4,"rt":$n[0].Single,"sn":"armRaise","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"armSpread","t":4,"rt":$n[0].Single,"sn":"armSpread","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"baseScale","t":4,"rt":$n[1].Vector3,"sn":"baseScale"},{"a":2,"n":"body","t":4,"rt":$n[1].Transform,"sn":"body"},{"a":1,"n":"bodyP","t":4,"rt":$n[1].Vector3,"sn":"bodyP"},{"a":1,"n":"bodyR","t":4,"rt":$n[1].Quaternion,"sn":"bodyR"},{"a":1,"n":"crouch","t":4,"rt":$n[0].Single,"sn":"crouch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"head","t":4,"rt":$n[1].Transform,"sn":"head"},{"a":1,"n":"headPitch","t":4,"rt":$n[0].Single,"sn":"headPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"headR","t":4,"rt":$n[1].Quaternion,"sn":"headR"},{"a":1,"n":"idleTime","t":4,"rt":$n[0].Single,"sn":"idleTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"lean","t":4,"rt":$n[0].Single,"sn":"lean","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"legL","t":4,"rt":$n[1].Transform,"sn":"legL"},{"a":1,"n":"legLR","t":4,"rt":$n[1].Quaternion,"sn":"legLR"},{"a":2,"n":"legR","t":4,"rt":$n[1].Transform,"sn":"legR"},{"a":1,"n":"legRR","t":4,"rt":$n[1].Quaternion,"sn":"legRR"},{"a":2,"n":"onFootstep","t":4,"rt":Function,"sn":"onFootstep"},{"a":2,"n":"poseSpeed","t":4,"rt":$n[0].Single,"sn":"poseSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"punch","t":4,"rt":$n[0].Single,"sn":"punch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"stepRate","t":4,"rt":$n[0].Single,"sn":"stepRate","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"walkAmount","t":4,"rt":$n[0].Single,"sn":"walkAmount","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"walkPhase","t":4,"rt":$n[0].Single,"sn":"walkPhase","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*MonsterRig end.*/

    /*VoxelVillage start.*/
    $m("VoxelVillage", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"BreakAll","t":8,"pi":[{"n":"from","pt":$n[1].Vector3,"ps":0}],"sn":"BreakAll","rt":$n[0].Void,"p":[$n[1].Vector3]},{"a":2,"n":"BreakArea","t":8,"pi":[{"n":"center","pt":$n[1].Vector3,"ps":0},{"n":"radius","pt":$n[0].Single,"ps":1},{"n":"from","pt":$n[1].Vector3,"ps":2},{"n":"forward","pt":$n[1].Vector3,"ps":3}],"sn":"BreakArea","rt":$n[0].Int32,"p":[$n[1].Vector3,$n[0].Single,$n[1].Vector3,$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"BuildChunk","t":8,"pi":[{"n":"k","pt":$n[0].Int32,"ps":0}],"sn":"BuildChunk","rt":$n[0].Void,"p":[$n[0].Int32]},{"a":1,"n":"BuildDebris","t":8,"sn":"BuildDebris","rt":$n[0].Void},{"a":1,"n":"BuildRender","t":8,"sn":"BuildRender","rt":$n[0].Void},{"a":1,"n":"CubeMesh","t":8,"pi":[{"n":"t0","pt":$n[0].Int32,"ps":0},{"n":"t1","pt":$n[0].Int32,"ps":1},{"n":"t2","pt":$n[0].Int32,"ps":2},{"n":"t3","pt":$n[0].Int32,"ps":3},{"n":"t4","pt":$n[0].Int32,"ps":4},{"n":"t5","pt":$n[0].Int32,"ps":5}],"sn":"CubeMesh","rt":$n[1].Mesh,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32,$n[0].Int32]},{"a":1,"n":"DebrisMeshFor","t":8,"pi":[{"n":"ci","pt":$n[0].Int32,"ps":0}],"sn":"DebrisMeshFor","rt":$n[1].Mesh,"p":[$n[0].Int32]},{"a":1,"n":"Hash","is":true,"t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"Hash","rt":$n[0].Single,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"HeightAt","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0}],"sn":"HeightAt","rt":$n[0].Single,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"Idx","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"Idx","rt":$n[0].Int32,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"Init","t":8,"sn":"Init","rt":$n[0].Void},{"a":1,"n":"InitData","t":8,"sn":"InitData","rt":$n[0].Void},{"a":1,"n":"LocalCol","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0},{"n":"x","out":true,"pt":$n[0].Int32,"ps":1},{"n":"z","out":true,"pt":$n[0].Int32,"ps":2},{"n":"l","out":true,"pt":$n[1].Vector3,"ps":3}],"sn":"LocalCol","rt":$n[0].Boolean,"p":[$n[1].Vector3,$n[0].Int32,$n[0].Int32,$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"MarkDirty","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"z","pt":$n[0].Int32,"ps":1}],"sn":"MarkDirty","rt":$n[0].Void,"p":[$n[0].Int32,$n[0].Int32]},{"a":2,"n":"NearestStructure","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0}],"sn":"NearestStructure","rt":$n[1].Vector3,"p":[$n[1].Vector3]},{"a":2,"n":"NearestStructure","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0},{"n":"minHeight","pt":$n[0].Single,"ps":1}],"sn":"NearestStructure$1","rt":$n[1].Vector3,"p":[$n[1].Vector3,$n[0].Single]},{"a":1,"n":"RebuildDirty","t":8,"sn":"RebuildDirty","rt":$n[0].Void},{"a":2,"n":"RegionAt","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0}],"sn":"RegionAt","rt":$n[0].Int32,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"Remove","t":8,"pi":[{"n":"ci","pt":$n[0].Int32,"ps":0}],"sn":"Remove","rt":$n[0].Int32,"p":[$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"SpawnDebris","t":8,"pi":[{"n":"list","pt":$n[4].List$1(System.Int32),"ps":0},{"n":"lfrom","pt":$n[1].Vector3,"ps":1},{"n":"maxCount","pt":$n[0].Int32,"ps":2}],"sn":"SpawnDebris","rt":$n[0].Void,"p":[$n[4].List$1(System.Int32),$n[1].Vector3,$n[0].Int32]},{"a":1,"n":"StackTop","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"z","pt":$n[0].Int32,"ps":1}],"sn":"StackTop","rt":$n[0].Single,"p":[$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"StandHeightAt","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0}],"sn":"StandHeightAt","rt":$n[0].Single,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"StaticSolid","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"y","pt":$n[0].Int32,"ps":1},{"n":"z","pt":$n[0].Int32,"ps":2}],"sn":"StaticSolid","rt":$n[0].Boolean,"p":[$n[0].Int32,$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"TopAlive","t":8,"pi":[{"n":"x","pt":$n[0].Int32,"ps":0},{"n":"z","pt":$n[0].Int32,"ps":1}],"sn":"TopAlive","rt":$n[0].Int32,"p":[$n[0].Int32,$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"BrokenFraction","t":16,"rt":$n[0].Single,"g":{"a":2,"n":"get_BrokenFraction","t":8,"rt":$n[0].Single,"fg":"BrokenFraction","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"BrokenFraction"},{"a":2,"n":"Count","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Count","t":8,"rt":$n[0].Int32,"fg":"Count","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Count"},{"a":1,"n":"DX","is":true,"t":4,"rt":$n[0].Array.type(System.Int32),"sn":"DX","ro":true},{"a":1,"n":"DY","is":true,"t":4,"rt":$n[0].Array.type(System.Int32),"sn":"DY","ro":true},{"a":1,"n":"DZ","is":true,"t":4,"rt":$n[0].Array.type(System.Int32),"sn":"DZ","ro":true},{"a":1,"n":"FACE","is":true,"t":4,"rt":System.Array.type(System.Array.type(UnityEngine.Vector3)),"sn":"FACE","ro":true},{"a":1,"n":"FUV","is":true,"t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"FUV","ro":true},{"a":2,"n":"LastError","is":true,"t":4,"rt":$n[0].String,"sn":"LastError"},{"a":1,"n":"SEE_THROUGH","is":true,"t":4,"rt":$n[0].Array.type(System.Int32),"sn":"SEE_THROUGH","ro":true},{"a":1,"n":"SHADE","is":true,"t":4,"rt":$n[0].Array.type(System.Single),"sn":"SHADE","ro":true},{"a":1,"n":"alive","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"alive"},{"a":2,"n":"blockHeight","t":4,"rt":$n[0].Single,"sn":"blockHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"breakHeight","t":4,"rt":$n[0].Single,"sn":"breakHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"cells","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"cells"},{"a":1,"n":"chunkMesh","t":4,"rt":System.Array.type(UnityEngine.Mesh),"sn":"chunkMesh"},{"a":2,"n":"chunkSize","t":4,"rt":$n[0].Int32,"sn":"chunkSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"cx","t":4,"rt":$n[0].Int32,"sn":"cx","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"cz","t":4,"rt":$n[0].Int32,"sn":"cz","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"dF","t":4,"rt":System.Array.type(UnityEngine.MeshFilter),"sn":"dF"},{"a":1,"n":"dLife","t":4,"rt":$n[0].Array.type(System.Single),"sn":"dLife"},{"a":1,"n":"dOn","t":4,"rt":$n[0].Array.type(System.Boolean),"sn":"dOn"},{"a":1,"n":"dScale","t":4,"rt":$n[0].Array.type(System.Single),"sn":"dScale"},{"a":1,"n":"dSpin","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"dSpin"},{"a":1,"n":"dT","t":4,"rt":System.Array.type(UnityEngine.Transform),"sn":"dT"},{"a":1,"n":"dVel","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"dVel"},{"a":1,"n":"dataReady","t":4,"rt":$n[0].Boolean,"sn":"dataReady","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"debrisPerHit","t":4,"rt":$n[0].Int32,"sn":"debrisPerHit","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"decoCell","t":4,"rt":$n[0].Array.type(System.Int32),"sn":"decoCell"},{"a":1,"n":"decoCount","t":4,"rt":$n[0].Array.type(System.Int32),"sn":"decoCount"},{"a":1,"n":"decoFirst","t":4,"rt":$n[0].Array.type(System.Int32),"sn":"decoFirst"},{"a":2,"n":"decoTS","t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"decoTS"},{"a":2,"n":"decoUV","t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"decoUV"},{"a":2,"n":"decoV","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"decoV"},{"a":1,"n":"destroyed","t":4,"rt":$n[0].Int32,"sn":"destroyed","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"dirty","t":4,"rt":$n[0].Array.type(System.Boolean),"sn":"dirty"},{"a":2,"n":"edgeNoise","t":4,"rt":$n[0].Single,"sn":"edgeNoise","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"flags","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"flags"},{"a":2,"n":"gravity","t":4,"rt":$n[0].Single,"sn":"gravity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"groundHeight","t":4,"rt":$n[0].Single,"sn":"groundHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"groundStatic","t":4,"rt":$n[0].Array.type(System.Single),"sn":"groundStatic"},{"a":2,"n":"gx0","t":4,"rt":$n[0].Int32,"sn":"gx0","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"gy0","t":4,"rt":$n[0].Int32,"sn":"gy0","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"gz0","t":4,"rt":$n[0].Int32,"sn":"gz0","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"hitBuf","t":4,"rt":$n[4].List$1(System.Int32),"sn":"hitBuf"},{"a":1,"n":"ib","t":4,"rt":$n[4].List$1(System.Int32),"sn":"ib"},{"a":1,"n":"inited","t":4,"rt":$n[0].Boolean,"sn":"inited","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"mapHalfExtents","t":4,"rt":$n[1].Vector2,"sn":"mapHalfExtents"},{"a":2,"n":"material","t":4,"rt":$n[1].Material,"sn":"material"},{"a":2,"n":"natTop","t":4,"rt":$n[0].Array.type(System.Single),"sn":"natTop"},{"a":1,"n":"nextDebris","t":4,"rt":$n[0].Int32,"sn":"nextDebris","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"poolSize","t":4,"rt":$n[0].Int32,"sn":"poolSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"sea","t":4,"rt":$n[0].Single,"sn":"sea","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"standTop","t":4,"rt":$n[0].Array.type(System.Single),"sn":"standTop"},{"a":2,"n":"sx","t":4,"rt":$n[0].Int32,"sn":"sx","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"sy","t":4,"rt":$n[0].Int32,"sn":"sy","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"sz","t":4,"rt":$n[0].Int32,"sn":"sz","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"tb","t":4,"rt":$n[4].List$1(UnityEngine.Vector2),"sn":"tb"},{"a":1,"n":"tileCube","t":4,"rt":$n[4].Dictionary$2(System.Int32,UnityEngine.Mesh),"sn":"tileCube"},{"a":2,"n":"tiles","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"tiles"},{"a":1,"n":"total","t":4,"rt":$n[0].Int32,"sn":"total","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"typeCube","t":4,"rt":System.Array.type(UnityEngine.Mesh),"sn":"typeCube"},{"a":1,"n":"ub","t":4,"rt":$n[4].List$1(UnityEngine.Vector2),"sn":"ub"},{"a":1,"n":"vb","t":4,"rt":$n[4].List$1(UnityEngine.Vector3),"sn":"vb"},{"a":2,"n":"wade","t":4,"rt":$n[0].Single,"sn":"wade","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"water","t":4,"rt":$n[0].Array.type(System.Byte),"sn":"water"}]}; }, $n);
    /*VoxelVillage end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    }});
