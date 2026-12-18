/**
 * @version 1.0.9784.26612
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*CFZA.Playable.TextOutlineCopies start.*/
    /** @namespace CFZA.Playable */

    /**
     * Luna-safe text outline / drop shadow. UGUI Outline/Shadow mesh effects render badly in Luna,
     so this builds plain Text copies behind the source text (as earlier siblings) and keeps them
     in sync (text, size, scale, alpha, active state).
     *
     * @public
     * @class CFZA.Playable.TextOutlineCopies
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CFZA.Playable.TextOutlineCopies", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            outlineColor: null,
            outlineSize: 0,
            shadow: false,
            shadowColor: null,
            shadowOffset: null,
            src: null,
            copies: null,
            offsets: null,
            baseColors: null,
            lastText: null
        },
        ctors: {
            init: function () {
                this.outlineColor = new UnityEngine.Color();
                this.shadowColor = new UnityEngine.Color();
                this.shadowOffset = new UnityEngine.Vector2();
                this.outlineColor = new pc.Color( 0, 0, 0, 1 );
                this.outlineSize = 4.0;
                this.shadow = true;
                this.shadowColor = new pc.Color( 0.0, 0.0, 0.0, 0.6 );
                this.shadowOffset = new pc.Vec2( 6.0, -8.0 );
            }
        },
        methods: {
            /*CFZA.Playable.TextOutlineCopies.Awake start.*/
            Awake: function () {
                this.src = this.GetComponent(UnityEngine.UI.Text);
                this.Build();
            },
            /*CFZA.Playable.TextOutlineCopies.Awake end.*/

            /*CFZA.Playable.TextOutlineCopies.Build start.*/
            Build: function () {
                var $t;
                var d = this.outlineSize;
                var offs = new (System.Collections.Generic.List$1(UnityEngine.Vector2)).ctor();
                var cols = new (System.Collections.Generic.List$1(UnityEngine.Color)).ctor();
                if (this.shadow) {
                    offs.add(this.shadowOffset.$clone());
                    cols.add(this.shadowColor.$clone());
                }
                var dirs = System.Array.init([
                    new pc.Vec2( -d, 0 ), 
                    new pc.Vec2( d, 0 ), 
                    new pc.Vec2( 0, -d ), 
                    new pc.Vec2( 0, d ), 
                    new pc.Vec2( -d, -d ).scale( 0.71 ), 
                    new pc.Vec2( d, -d ).scale( 0.71 ), 
                    new pc.Vec2( -d, d ).scale( 0.71 ), 
                    new pc.Vec2( d, d ).scale( 0.71 )
                ], UnityEngine.Vector2);
                $t = Bridge.getEnumerator(dirs);
                try {
                    while ($t.moveNext()) {
                        var v = $t.Current.$clone();
                        offs.add(v.$clone());
                        cols.add(this.outlineColor.$clone());
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                this.offsets = offs.ToArray();
                this.baseColors = cols.ToArray();
                this.copies = System.Array.init(this.offsets.length, null, UnityEngine.UI.Text);
                var parent = this.transform.parent;
                var index = this.transform.GetSiblingIndex();
                for (var i = 0; i < this.copies.length; i = (i + 1) | 0) {
                    var go = new UnityEngine.GameObject.$ctor3((this.name || "") + "_outline" + i, UnityEngine.RectTransform);
                    go.layer = this.gameObject.layer;
                    var rt = Bridge.cast(go.transform, UnityEngine.RectTransform);
                    rt.SetParent(parent, false);
                    rt.SetSiblingIndex(index); // behind the source text
                    index = (index + 1) | 0;
                    var t = go.AddComponent(UnityEngine.UI.Text);
                    t.raycastTarget = false;
                    this.copies[i] = t;
                }
                this.Sync(true);
            },
            /*CFZA.Playable.TextOutlineCopies.Build end.*/

            /*CFZA.Playable.TextOutlineCopies.Sync start.*/
            Sync: function (force) {
                if (this.copies == null || UnityEngine.MonoBehaviour.op_Equality(this.src, null)) {
                    return;
                }
                var srt = this.src.rectTransform;
                for (var i = 0; i < this.copies.length; i = (i + 1) | 0) {
                    var c = this.copies[i];
                    if (UnityEngine.MonoBehaviour.op_Equality(c, null)) {
                        continue;
                    }
                    if (force || !Bridge.referenceEquals(this.lastText, this.src.text)) {
                        c.font = this.src.font;
                        c.fontSize = this.src.fontSize;
                        c.fontStyle = this.src.fontStyle;
                        c.alignment = this.src.alignment;
                        c.horizontalOverflow = this.src.horizontalOverflow;
                        c.verticalOverflow = this.src.verticalOverflow;
                        c.text = this.src.text;
                    }
                    var rt = c.rectTransform;
                    rt.anchorMin = srt.anchorMin.$clone();
                    rt.anchorMax = srt.anchorMax.$clone();
                    rt.pivot = srt.pivot.$clone();
                    rt.sizeDelta = srt.sizeDelta.$clone();
                    rt.localScale = srt.localScale.$clone();
                    rt.localRotation = srt.localRotation.$clone();
                    var off = srt.localRotation.transformVector( new pc.Vec3( this.offsets[i].x * srt.localScale.x, this.offsets[i].y * srt.localScale.y, 0.0 ) );
                    rt.anchoredPosition = srt.anchoredPosition.$clone().add( new pc.Vec2( off.x, off.y ) );
                    var bc = this.baseColors[i].$clone();
                    bc.a *= this.src.color.a;
                    c.color = bc.$clone();
                    c.enabled = this.src.enabled;
                }
                this.lastText = this.src.text;
            },
            /*CFZA.Playable.TextOutlineCopies.Sync end.*/

            /*CFZA.Playable.TextOutlineCopies.LateUpdate start.*/
            LateUpdate: function () {
                this.Sync(false);
            },
            /*CFZA.Playable.TextOutlineCopies.LateUpdate end.*/

            /*CFZA.Playable.TextOutlineCopies.OnEnable start.*/
            OnEnable: function () {
                this.SetCopiesActive(true);
                this.Sync(true);
            },
            /*CFZA.Playable.TextOutlineCopies.OnEnable end.*/

            /*CFZA.Playable.TextOutlineCopies.OnDisable start.*/
            OnDisable: function () {
                this.SetCopiesActive(false);
            },
            /*CFZA.Playable.TextOutlineCopies.OnDisable end.*/

            /*CFZA.Playable.TextOutlineCopies.SetCopiesActive start.*/
            SetCopiesActive: function (a) {
                if (this.copies == null) {
                    return;
                }
                for (var i = 0; i < this.copies.length; i = (i + 1) | 0) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.copies[i], null)) {
                        this.copies[i].gameObject.SetActive(a);
                    }
                }
            },
            /*CFZA.Playable.TextOutlineCopies.SetCopiesActive end.*/


        }
    });
    /*CFZA.Playable.TextOutlineCopies end.*/

    /*CFZAAimInput start.*/
    /**
     * Full-screen touch layer of the gameplay HUD: drag = look around (player cannot move),
     a short tap = shoot at the tapped point.
     *
     * @public
     * @class CFZAAimInput
     * @augments UnityEngine.MonoBehaviour
     * @implements  UnityEngine.EventSystems.IPointerDownHandler
     * @implements  UnityEngine.EventSystems.IDragHandler
     * @implements  UnityEngine.EventSystems.IPointerUpHandler
     */
    Bridge.define("CFZAAimInput", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IDragHandler,UnityEngine.EventSystems.IPointerUpHandler],
        fields: {
            playable: null,
            tapThreshold: 0,
            travelled: 0
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnDrag", "UnityEngine$EventSystems$IDragHandler$OnDrag",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
                this.tapThreshold = 28.0;
            }
        },
        methods: {
            /*CFZAAimInput.SetPlayable start.*/
            SetPlayable: function (value) {
                this.playable = value;
            },
            /*CFZAAimInput.SetPlayable end.*/

            /*CFZAAimInput.OnPointerDown start.*/
            OnPointerDown: function (eventData) {
                this.travelled = 0.0;
            },
            /*CFZAAimInput.OnPointerDown end.*/

            /*CFZAAimInput.OnDrag start.*/
            OnDrag: function (eventData) {
                this.travelled += eventData.delta.length();
                this.playable.Look(eventData.delta);
            },
            /*CFZAAimInput.OnDrag end.*/

            /*CFZAAimInput.OnPointerUp start.*/
            OnPointerUp: function (eventData) {
                if (this.travelled < this.tapThreshold) {
                    this.playable.FireAtScreenPoint(eventData.position);
                }
            },
            /*CFZAAimInput.OnPointerUp end.*/


        }
    });
    /*CFZAAimInput end.*/

    /*CFZACtaTrigger start.*/
    /**
     * When the CTA (end card) shows. Same values as the Luna field "CTA after".
     *
     * @public
     * @class CFZACtaTrigger
     */
    Bridge.define("CFZACtaTrigger", {
        $kind: 6,
        statics: {
            fields: {
                AfterGunSelect: 0,
                AfterTarget1: 1,
                AfterTarget2: 2,
                AfterTarget3: 3
            }
        }
    });
    /*CFZACtaTrigger end.*/

    /*CFZAHoldButton start.*/
    /**
     * Press-and-hold button (FIRE). Fires OnPressed on touch down; Held stays true while touched.
     *
     * @public
     * @class CFZAHoldButton
     * @augments UnityEngine.MonoBehaviour
     * @implements  UnityEngine.EventSystems.IPointerDownHandler
     * @implements  UnityEngine.EventSystems.IPointerUpHandler
     * @implements  UnityEngine.EventSystems.IPointerExitHandler
     */
    Bridge.define("CFZAHoldButton", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler,UnityEngine.EventSystems.IPointerExitHandler],
        fields: {
            OnPressed: null,
            held: false,
            baseScale: null
        },
        props: {
            Held: {
                get: function () {
                    return this.held;
                }
            }
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp",
            "OnPointerExit", "UnityEngine$EventSystems$IPointerExitHandler$OnPointerExit"
        ],
        ctors: {
            init: function () {
                this.baseScale = new UnityEngine.Vector3();
                this.baseScale = new pc.Vec3( 1, 1, 1 );
            }
        },
        methods: {
            /*CFZAHoldButton.Awake start.*/
            Awake: function () {
                this.baseScale = this.transform.localScale.$clone();
            },
            /*CFZAHoldButton.Awake end.*/

            /*CFZAHoldButton.OnPointerDown start.*/
            OnPointerDown: function (eventData) {
                this.held = true;
                this.transform.localScale = this.baseScale.$clone().clone().scale( 0.9 );
                if (!Bridge.staticEquals(this.OnPressed, null)) {
                    this.OnPressed();
                }
            },
            /*CFZAHoldButton.OnPointerDown end.*/

            /*CFZAHoldButton.OnPointerUp start.*/
            OnPointerUp: function (eventData) {
                this.Release();
            },
            /*CFZAHoldButton.OnPointerUp end.*/

            /*CFZAHoldButton.OnPointerExit start.*/
            OnPointerExit: function (eventData) {
                this.Release();
            },
            /*CFZAHoldButton.OnPointerExit end.*/

            /*CFZAHoldButton.OnDisable start.*/
            OnDisable: function () {
                this.Release();
            },
            /*CFZAHoldButton.OnDisable end.*/

            /*CFZAHoldButton.Release start.*/
            Release: function () {
                this.held = false;
                this.transform.localScale = this.baseScale.$clone();
            },
            /*CFZAHoldButton.Release end.*/


        }
    });
    /*CFZAHoldButton end.*/

    /*CFZAOrientation start.*/
    /**
     * Portrait + landscape support. Portrait keeps the 1080x1920 layout (match width);
     landscape matches height so corner-anchored HUD keeps its size, places the gun cards
     side by side and shifts the held gun to the right of the wider screen.
     *
     * @public
     * @class CFZAOrientation
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CFZAOrientation", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            scaler: null,
            layouts: null,
            guns: null,
            landscapeGunOffsets: null,
            lastW: 0,
            lastH: 0
        },
        props: {
            IsLandscape: {
                get: function () {
                    return UnityEngine.Screen.width > UnityEngine.Screen.height;
                }
            }
        },
        ctors: {
            init: function () {
                this.lastW = -1;
                this.lastH = -1;
            }
        },
        methods: {
            /*CFZAOrientation.Awake start.*/
            Awake: function () {
                this.Capture();
                this.Apply();
            },
            /*CFZAOrientation.Awake end.*/

            /*CFZAOrientation.Capture start.*/
            /**
             * Remembers the portrait layout once per element (the scene is authored in portrait).
             *
             * @instance
             * @private
             * @this CFZAOrientation
             * @memberof CFZAOrientation
             * @return  {void}
             */
            Capture: function () {
                if (this.layouts == null) {
                    return;
                }
                for (var i = 0; i < this.layouts.length; i = (i + 1) | 0) {
                    var l = this.layouts[i];
                    if (l == null || UnityEngine.Component.op_Equality(l.target, null) || l.captured) {
                        continue;
                    }
                    l.captured = true;
                    l.portraitPosition = l.target.anchoredPosition.$clone();
                    var sc = l.target.localScale.$clone();
                    l.portraitScale = sc.lengthSq() < 0.0001 ? new pc.Vec3( 1, 1, 1 ) : sc.$clone();
                }
            },
            /*CFZAOrientation.Capture end.*/

            /*CFZAOrientation.Update start.*/
            Update: function () {
                if (UnityEngine.Screen.width !== this.lastW || UnityEngine.Screen.height !== this.lastH) {
                    this.Apply();
                }
            },
            /*CFZAOrientation.Update end.*/

            /*CFZAOrientation.Apply start.*/
            Apply: function () {
                this.Capture();
                this.lastW = UnityEngine.Screen.width;
                this.lastH = UnityEngine.Screen.height;
                var land = this.lastW > this.lastH;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.scaler, null)) {
                    this.scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    this.scaler.referenceResolution = new pc.Vec2( 1080.0, 1920.0 );
                    this.scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    // landscape: 1920 canvas units tall, wide canvas
                    this.scaler.matchWidthOrHeight = land ? 1.0 : 0.0;
                }
                if (this.layouts != null) {
                    for (var i = 0; i < this.layouts.length; i = (i + 1) | 0) {
                        var l = this.layouts[i];
                        if (l == null || UnityEngine.Component.op_Equality(l.target, null)) {
                            continue;
                        }
                        l.target.anchoredPosition = land ? l.landscapePosition.$clone() : l.portraitPosition.$clone();
                        l.target.localScale = land ? l.portraitScale.$clone().clone().scale( l.landscapeScale ) : l.portraitScale.$clone();
                    }
                }
                if (this.guns != null) {
                    for (var i1 = 0; i1 < this.guns.length; i1 = (i1 + 1) | 0) {
                        if (UnityEngine.MonoBehaviour.op_Equality(this.guns[i1], null)) {
                            continue;
                        }
                        var offset = land && this.landscapeGunOffsets != null && i1 < this.landscapeGunOffsets.length ? this.landscapeGunOffsets[i1].$clone() : pc.Vec3.ZERO.clone();
                        this.guns[i1].layoutOffset = offset.$clone();
                    }
                }
            },
            /*CFZAOrientation.Apply end.*/


        }
    });
    /*CFZAOrientation end.*/

    /*CFZAOrientation+Layout start.*/
    Bridge.define("CFZAOrientation.Layout", {
        $kind: 1002,
        fields: {
            target: null,
            landscapePosition: null,
            landscapeScale: 0,
            portraitPosition: null,
            portraitScale: null,
            captured: false
        },
        ctors: {
            init: function () {
                this.landscapePosition = new UnityEngine.Vector2();
                this.portraitPosition = new UnityEngine.Vector2();
                this.portraitScale = new UnityEngine.Vector3();
                this.landscapeScale = 1.0;
                this.portraitScale = new pc.Vec3( 1, 1, 1 );
            }
        }
    });
    /*CFZAOrientation+Layout end.*/

    /*CFZAPlayable start.*/
    Bridge.define("CFZAPlayable", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            ctaTrigger: 0,
            selectionScreen: null,
            instruction: null,
            cards: null,
            cardBorders: null,
            cardVideos: null,
            cardPlayers: null,
            defaultVideos: null,
            cardButtons: null,
            pointerHand: null,
            highlightTime: 0,
            landscapeCardScale: 0,
            borderIdle: null,
            borderFlash: null,
            gameScreen: null,
            gameCamera: null,
            guns: null,
            gunIcons: null,
            hotbarIcon: null,
            progressText: null,
            hintText: null,
            crosshair: null,
            zoomButton: null,
            zoomLabel: null,
            fireButton: null,
            fireTutorial: null,
            lookTutorial: null,
            holdTutorial: null,
            holdRing: null,
            holdNeeded: 0,
            lookHand: null,
            lookTutorialDrag: 0,
            shotClips: null,
            hitClip: null,
            clickClip: null,
            defaultMusic: null,
            timeEnd: 0,
            normalFov: 0,
            zoomFov: 0,
            lookSpeed: 0,
            yawLimit: 0,
            pitchUpLimit: 0,
            pitchDownLimit: 0,
            targetCount: 0,
            endCard: null,
            endPanel: null,
            endTitle: null,
            endSubtitle: null,
            ctaRect: null,
            ctaButton: null,
            endCardTap: null,
            baseFont: null,
            highlightClock: 0,
            clock: 0,
            highlighted: 0,
            selectedGun: 0,
            targetsHit: 0,
            started: false,
            ended: false,
            zoomed: false,
            firedOnce: false,
            tutorialStage: 0,
            dragTotal: 0,
            nextShot: 0,
            yaw: 0,
            pitch: 0,
            baseEuler: null,
            crossTimer: 0,
            endClock: 0,
            ctaOnCardClick: false,
            holdTime: 0,
            pendingEnd: 0
        },
        ctors: {
            init: function () {
                this.borderIdle = new UnityEngine.Color();
                this.borderFlash = new UnityEngine.Color();
                this.baseEuler = new UnityEngine.Vector3();
                this.ctaTrigger = CFZACtaTrigger.AfterTarget3;
                this.highlightTime = 1.3;
                this.landscapeCardScale = 1.35;
                this.borderIdle = new pc.Color( 0.78, 0.78, 0.78, 1 );
                this.borderFlash = new pc.Color( 1.0, 0.85, 0.15, 1 );
                this.holdNeeded = 0.8;
                this.lookTutorialDrag = 160.0;
                this.timeEnd = 40.0;
                this.normalFov = 60.0;
                this.zoomFov = 24.0;
                this.lookSpeed = 0.08;
                this.yawLimit = 30.0;
                this.pitchUpLimit = 14.0;
                this.pitchDownLimit = 12.0;
                this.targetCount = 3;
                this.baseFont = new (System.Collections.Generic.Dictionary$2(UnityEngine.UI.Text,System.Int32)).ctor();
                this.selectedGun = -1;
                this.endClock = -1.0;
                this.pendingEnd = -1.0;
            }
        },
        methods: {
            /*CFZAPlayable.Start start.*/
            Start: function () {
                this.cardButtons[0].onClick.AddListener(Bridge.fn.cacheBind(this, this.ChooseMinigun));
                this.cardButtons[1].onClick.AddListener(Bridge.fn.cacheBind(this, this.ChooseDesertEagle));
                this.zoomButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.ToggleZoom));
                this.fireButton.OnPressed = Bridge.fn.cacheBind(this, this.OnFirePressed);
                this.ctaButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OpenStore));
                this.endCardTap.onClick.AddListener(Bridge.fn.cacheBind(this, this.OpenStore));

                this.selectionScreen.SetActive(true);
                this.gameScreen.SetActive(false);
                this.endCard.SetActive(false);
                for (var i = 0; i < this.guns.length; i = (i + 1) | 0) {
                    this.guns[i].gameObject.SetActive(false);
                }
                this.ApplyLunaSettings();
                for (var i1 = 0; i1 < this.cardPlayers.length; i1 = (i1 + 1) | 0) {
                    this.StartVideo(i1);
                }
                this.gameCamera.fieldOfView = this.normalFov;
                this.baseEuler = this.gameCamera.transform.localEulerAngles.$clone();
            },
            /*CFZAPlayable.Start end.*/

            /*CFZAPlayable.Update start.*/
            Update: function () {
                var dt = UnityEngine.Time.deltaTime;
                this.clock += dt;
                if (this.selectedGun < 0) {
                    this.UpdateSelection(dt);
                } else {
                    this.UpdateGame(dt);
                }

                if (this.timeEnd > 0.0 && !this.ended && this.pendingEnd < 0.0 && this.clock >= this.timeEnd) {
                    this.ShowEndCard();
                }
                if (this.pendingEnd >= 0.0) {
                    this.pendingEnd -= dt;
                    if (this.pendingEnd < 0.0) {
                        this.ShowEndCard();
                    }
                }
                if (this.endClock >= 0.0) {
                    this.UpdateEndCard(dt);
                }
            },
            /*CFZAPlayable.Update end.*/

            /*CFZAPlayable.UpdateSelection start.*/
            UpdateSelection: function (dt) {

                this.highlightClock += dt;
                if (this.highlightClock >= this.highlightTime) {
                    this.highlightClock -= this.highlightTime;
                    this.highlighted = (1 - this.highlighted) | 0;
                }
                var phase = this.highlightClock / this.highlightTime;
                var pulse = Math.abs(Math.sin(phase * UnityEngine.Mathf.PI * 2.0));
                var baseScale = UnityEngine.Screen.width > UnityEngine.Screen.height ? this.landscapeCardScale : 1.0;
                for (var i = 0; i < this.cards.length; i = (i + 1) | 0) {
                    var on = i === this.highlighted;
                    var s = (on ? 1.0 + 0.045 * pulse : 1.0) * baseScale;
                    this.cards[i].localScale = new pc.Vec3().lerp( this.cards[i].localScale, new pc.Vec3( s, s, 1.0 ), dt * 14.0 );
                    this.cardBorders[i].color = on ? pc.Color.lerp( this.borderIdle, this.borderFlash, pulse ) : this.borderIdle.$clone();
                }

                if (UnityEngine.Component.op_Inequality(this.pointerHand, null)) {
                    var target = this.cards[this.highlighted].anchoredPosition.$clone().add( new pc.Vec2( 260.0, -120.0 ) );
                    this.pointerHand.anchoredPosition = new pc.Vec2().lerp( this.pointerHand.anchoredPosition, target, dt * 9.0 );
                    var tap = UnityEngine.Mathf.Max(0.0, Math.sin(phase * UnityEngine.Mathf.PI * 4.0));
                    var hs = 1.0 - tap * 0.14;
                    this.pointerHand.localScale = new pc.Vec3( hs, hs, 1.0 );
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.instruction, null)) {
                    var k = (1.0 + Math.sin(this.clock * 5.0) * 0.05) * (UnityEngine.Screen.width > UnityEngine.Screen.height ? 1.3 : 1.0);
                    this.instruction.rectTransform.localScale = new pc.Vec3( k, k, 1.0 );
                }
            },
            /*CFZAPlayable.UpdateSelection end.*/

            /*CFZAPlayable.ApplyLunaSettings start.*/
            ApplyLunaSettings: function () {
                var luna = LunaController.Instance;
                if (UnityEngine.MonoBehaviour.op_Equality(luna, null)) {
                    luna = UnityEngine.Object.FindObjectOfType(LunaController);
                }
                var music = this.defaultMusic;
                if (UnityEngine.MonoBehaviour.op_Inequality(luna, null)) {
                    this.timeEnd = luna.timeEnd;
                    this.ctaOnCardClick = luna.ctaOnCardClick;
                    this.ctaTrigger = Math.max(0, Math.min(luna.ctaAfter, 3));
                    if (luna.card1Video != null) {
                        this.defaultVideos[0] = luna.card1Video;
                    }
                    if (luna.card2Video != null) {
                        this.defaultVideos[1] = luna.card2Video;
                    }
                    if (luna.backgroundMusic != null) {
                        music = luna.backgroundMusic;
                    }
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(CFZASound.Instance, null)) {
                    CFZASound.Instance.SetMusic(music);
                }
            },
            /*CFZAPlayable.ApplyLunaSettings end.*/

            /*CFZAPlayable.StartVideo start.*/
            StartVideo: function (card) {
                var vp = this.cardPlayers[card];
                if (UnityEngine.Component.op_Equality(vp, null)) {
                    return;
                }
                var clip = this.defaultVideos != null && card < this.defaultVideos.length ? this.defaultVideos[card] : null;
                if (clip == null) {
                    return;
                }
                this.StartCoroutine$1(this.PlayVideo(vp, clip));
            },
            /*CFZAPlayable.StartVideo end.*/

            /*CFZAPlayable.PlayVideo start.*/
            /**
             * Luna VideoPlayer rules (from its runtime): OnEnable crashes on a null clip, and the clip setter only
             creates the HTML video element while the component is enabled. So: enable first (the scene keeps the
             placeholder clip), then assign the final clip, mute it (browsers only autoplay muted video) and play.
             Retried a few frames in case the component is not initialised yet.
             *
             * @instance
             * @private
             * @this CFZAPlayable
             * @memberof CFZAPlayable
             * @param   {UnityEngine.Video.VideoPlayer}     vp      
             * @param   {UnityEngine.Video.VideoClip}       clip
             * @return  {System.Collections.IEnumerator}
             */
            PlayVideo: function (vp, clip) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    attempt,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    vp.isLooping = true;
                                        vp.enabled = true;
                                        attempt = 0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( attempt < 6 ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 12;
                                    continue;
                                }
                                case 2: {
                                    if (attempt > 0) {
                                            $step = 3;
                                            continue;
                                        } 
                                        $step = 5;
                                        continue;
                                }
                                case 3: {
                                    $enumerator.current = null;
                                        $step = 4;
                                        return true;
                                }
                                case 4: {
                                    $step = 5;
                                    continue;
                                }
                                case 5: {
                                    if (this.selectedGun >= 0) {
                                            $step = 6;
                                            continue;
                                        } 
                                        $step = 7;
                                        continue;
                                }
                                case 6: {
                                    return false;
                                }
                                case 7: {
                                    vp.clip = null == clip ? vp.clip : clip;
                                        vp.SetDirectAudioMute(0, true);
                                        vp.Play();
                                        $enumerator.current = null;
                                        $step = 8;
                                        return true;
                                }
                                case 8: {
                                    if (vp.isPlaying) {
                                            $step = 9;
                                            continue;
                                        } 
                                        $step = 10;
                                        continue;
                                }
                                case 9: {
                                    return false;
                                }
                                case 10: {
                                    $step = 11;
                                    continue;
                                }
                                case 11: {
                                    attempt = (attempt + 1) | 0;
                                    $step = 1;
                                    continue;
                                }
                                case 12: {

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
            /*CFZAPlayable.PlayVideo end.*/

            /*CFZAPlayable.SetFitted start.*/
            /**
             * Sets a label and shrinks its font so the line never runs past maxWidth (canvas units).
             *
             * @instance
             * @private
             * @this CFZAPlayable
             * @memberof CFZAPlayable
             * @param   {UnityEngine.UI.Text}    label       
             * @param   {string}                 value       
             * @param   {number}                 maxWidth
             * @return  {void}
             */
            SetFitted: function (label, value, maxWidth) {
                if (UnityEngine.MonoBehaviour.op_Equality(label, null)) {
                    return;
                }
                var size = { };
                if (!this.baseFont.tryGetValue(label, size)) {
                    size.v = label.fontSize;
                    this.baseFont.setItem(label, size.v);
                }
                label.fontSize = size.v;
                label.text = value;
                var w = label.preferredWidth;
                if (w > maxWidth && w > 1.0) {
                    label.fontSize = UnityEngine.Mathf.Max(12, Math.floor(size.v * maxWidth / w));
                }
            },
            /*CFZAPlayable.SetFitted end.*/

            /*CFZAPlayable.ChooseMinigun start.*/
            ChooseMinigun: function () {
                this.ChooseGun(0);
            },
            /*CFZAPlayable.ChooseMinigun end.*/

            /*CFZAPlayable.ChooseDesertEagle start.*/
            ChooseDesertEagle: function () {
                this.ChooseGun(1);
            },
            /*CFZAPlayable.ChooseDesertEagle end.*/

            /*CFZAPlayable.MarkStarted start.*/
            MarkStarted: function () {
                if (this.started) {
                    return;
                }
                this.started = true;
                LunaController.GameStarted();
            },
            /*CFZAPlayable.MarkStarted end.*/

            /*CFZAPlayable.ChooseGun start.*/
            ChooseGun: function (card) {
                if (this.selectedGun >= 0) {
                    return;
                }
                if (this.ctaOnCardClick) {
                    // Luna option: tapping a card ends the playable and goes straight to the store (every tap)
                    this.ended = true;
                    CFZASound.Play(this.clickClip, 0.8);
                    LunaController.GameEnded();
                    LunaController.InstallFullGame();
                    return;
                }
                this.MarkStarted();
                this.selectedGun = card;
                for (var i = 0; i < this.guns.length; i = (i + 1) | 0) {
                    this.guns[i].gameObject.SetActive(i === card);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.hotbarIcon, null) && this.gunIcons != null && card < this.gunIcons.length) {
                    this.hotbarIcon.sprite = this.gunIcons[card];
                }
                this.selectionScreen.SetActive(false);
                this.gameScreen.SetActive(true);
                this.progressText.text = "TARGETS 0/" + this.targetCount;
                this.SetTutorialStage(0);
                CFZASound.Play(this.clickClip, 0.8);
                for (var i1 = 0; i1 < this.cardPlayers.length; i1 = (i1 + 1) | 0) {
                    if (UnityEngine.Component.op_Inequality(this.cardPlayers[i1], null)) {
                        this.cardPlayers[i1].Stop();
                    }
                }
                if (this.ctaTrigger === CFZACtaTrigger.AfterGunSelect) {
                    this.pendingEnd = 1.4;
                }
            },
            /*CFZAPlayable.ChooseGun end.*/

            /*CFZAPlayable.UpdateGame start.*/
            UpdateGame: function (dt) {
                var gun = this.guns[this.selectedGun];
                if (!this.ended && gun.automatic && this.fireButton.Held && this.clock >= this.nextShot) {
                    var spread = UnityEngine.Random.insideUnitCircle.$clone().scale( 0.006 );
                    this.Shoot(this.gameCamera.ViewportPointToRay(new pc.Vec3( 0.5 + spread.x, 0.5 + spread.y, 0.0 )));
                }

                var fov = this.zoomed ? this.zoomFov : this.normalFov;
                this.gameCamera.fieldOfView = pc.math.lerp(this.gameCamera.fieldOfView, fov, dt * 10.0);

                if (this.crossTimer > 0.0) {
                    this.crossTimer -= dt;
                    var k = Math.max(0, Math.min(1, this.crossTimer / 0.3));
                    this.crosshair.color = pc.Color.lerp( new pc.Color( 1, 1, 1, 1 ), new pc.Color( 1.0, 0.15, 0.1, 1 ), k );
                    this.crosshair.rectTransform.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (1.0 + 0.4 * k) );
                }

                if (this.tutorialStage === 0 && UnityEngine.Component.op_Inequality(this.lookHand, null)) {
                    // V01 style: hand swiping left/right under "DRAG TO LOOK AROUND"
                    var s = Math.sin(this.clock * 2.6);
                    this.lookHand.anchoredPosition = new pc.Vec2( s * 230.0, Math.abs(s) * -25.0 );
                    this.lookHand.localRotation = new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, 15.0 - s * 12.0 );
                }
                var holdTut = this.tutorialStage === 1 && this.selectedGun === 0;
                if (holdTut) {
                    // hand presses FIRE and keeps it down; the ring fills - the real hold fills it for real
                    if (this.fireButton.Held) {
                        this.holdTime += dt;
                    }
                    var demo = this.clock % 1.6;
                    var pressed = demo < 0.25 ? demo / 0.25 : (demo < 1.25 ? 1.0 : UnityEngine.Mathf.Max(0.0, 1.0 - (demo - 1.25) / 0.2));
                    if (UnityEngine.Component.op_Inequality(this.fireTutorial, null)) {
                        this.fireTutorial.anchoredPosition = new pc.Vec2().lerp( new pc.Vec2( 70.0, -90.0 ), new pc.Vec2( 10.0, -15.0 ), pressed );
                        var hs = 1.0 - pressed * 0.12;
                        this.fireTutorial.localScale = new pc.Vec3( hs, hs, 1.0 );
                    }
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.holdRing, null)) {
                        var demoFill = demo < 0.25 ? 0.0 : Math.max(0, Math.min(1, (demo - 0.25) / 1.0));
                        this.holdRing.fillAmount = this.fireButton.Held ? Math.max(0, Math.min(1, this.holdTime / this.holdNeeded)) : demoFill;
                    }
                    if (this.holdTime >= this.holdNeeded) {
                        this.SetTutorialStage(2);
                    }
                } else if (UnityEngine.Component.op_Inequality(this.fireTutorial, null) && this.fireTutorial.gameObject.activeSelf) {
                    var t = (this.clock % 1.0);
                    var press = t < 0.5 ? Math.sin(t / 0.5 * UnityEngine.Mathf.PI) : 0.0;
                    this.fireTutorial.anchoredPosition = new pc.Vec2( 40.0, -60.0 ).scale( (1.0 - press * 0.6) );
                    var s1 = 1.0 - press * 0.12;
                    this.fireTutorial.localScale = new pc.Vec3( s1, s1, 1.0 );
                }
            },
            /*CFZAPlayable.UpdateGame end.*/

            /*CFZAPlayable.Look start.*/
            Look: function (screenDelta) {
                if (this.selectedGun < 0 || this.ended) {
                    return;
                }
                this.dragTotal += screenDelta.length();
                if (this.tutorialStage === 0 && this.dragTotal >= this.lookTutorialDrag) {
                    this.SetTutorialStage(1);
                }
                var speed = this.lookSpeed * (this.zoomed ? 0.5 : 1.0);
                this.yaw = Math.max(-this.yawLimit, Math.min(this.yaw + screenDelta.x * speed, this.yawLimit));
                this.pitch = Math.max(-this.pitchUpLimit, Math.min(this.pitch - screenDelta.y * speed, this.pitchDownLimit));
                this.gameCamera.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( this.baseEuler.x + this.pitch, this.baseEuler.y + this.yaw, 0.0 );
            },
            /*CFZAPlayable.Look end.*/

            /*CFZAPlayable.OnFirePressed start.*/
            OnFirePressed: function () {
                if (this.selectedGun < 0 || this.ended) {
                    return;
                }
                this.Shoot(this.gameCamera.ViewportPointToRay(new pc.Vec3( 0.5, 0.5, 0.0 )));
            },
            /*CFZAPlayable.OnFirePressed end.*/

            /*CFZAPlayable.FireAtScreenCenter start.*/
            FireAtScreenCenter: function () {
                this.OnFirePressed();
            },
            /*CFZAPlayable.FireAtScreenCenter end.*/

            /*CFZAPlayable.FireAtScreenPoint start.*/
            FireAtScreenPoint: function (screenPoint) {
                if (this.selectedGun < 0 || this.ended) {
                    return;
                }
                this.Shoot(this.gameCamera.ScreenPointToRay(UnityEngine.Vector3.FromVector2(screenPoint)));
            },
            /*CFZAPlayable.FireAtScreenPoint end.*/

            /*CFZAPlayable.Shoot start.*/
            Shoot: function (ray) {
                if (this.clock < this.nextShot) {
                    return;
                }
                var gun = this.guns[this.selectedGun];
                this.nextShot = this.clock + gun.fireInterval;
                var hit = { v : new UnityEngine.RaycastHit() };
                var didHit = UnityEngine.Physics.Raycast$1(ray, hit, 200.0);
                gun.Fire$1(didHit ? hit.v.point.$clone() : ray.GetPoint(120.0));
                if (this.shotClips != null && this.selectedGun < this.shotClips.length) {
                    CFZASound.Play(this.shotClips[this.selectedGun], gun.automatic ? 0.7 : 0.55);
                }
                if (!this.firedOnce) {
                    this.firedOnce = true;
                    this.SetTutorialStage(2);
                }
                if (!didHit) {
                    return;
                }
                var target = hit.v.collider.GetComponent(CFZATarget);
                if (UnityEngine.MonoBehaviour.op_Equality(target, null) || !target.Hit(hit.v.point)) {
                    return;
                }
                this.OnTargetHit();
            },
            /*CFZAPlayable.Shoot end.*/

            /*CFZAPlayable.SetTutorialStage start.*/
            SetTutorialStage: function (stage) {
                this.tutorialStage = stage;
                if (UnityEngine.GameObject.op_Inequality(this.lookTutorial, null)) {
                    this.lookTutorial.SetActive(stage === 0);
                }
                if (UnityEngine.Component.op_Inequality(this.fireTutorial, null)) {
                    this.fireTutorial.gameObject.SetActive(stage === 1);
                }
                var hold = stage === 1 && this.selectedGun === 0;
                if (UnityEngine.GameObject.op_Inequality(this.holdTutorial, null)) {
                    this.holdTutorial.SetActive(hold);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.holdRing, null)) {
                    this.holdRing.gameObject.SetActive(hold);
                    this.holdRing.fillAmount = 0.0;
                }
                this.holdTime = 0.0;
                if (stage === 0) {
                    this.hintText.text = "";
                } else {
                    if (stage === 1) {
                        this.SetFitted(this.hintText, this.selectedGun === 0 ? "" : "TAP FIRE TO SHOOT!", 1000.0);
                    } else {
                        this.SetFitted(this.hintText, "ZOOM FOR FAR TARGETS!", 1000.0);
                    }
                }
            },
            /*CFZAPlayable.SetTutorialStage end.*/

            /*CFZAPlayable.OnTargetHit start.*/
            OnTargetHit: function () {
                this.targetsHit = (this.targetsHit + 1) | 0;
                this.crossTimer = 0.3;
                CFZASound.Play(this.hitClip, 0.8);
                this.progressText.text = "TARGETS " + this.targetsHit + "/" + this.targetCount;
                this.hintText.text = this.targetsHit >= this.targetCount ? "PERFECT!" : "NICE SHOT!";
                if (this.ended) {
                    return;
                }
                var needed = this.ctaTrigger === CFZACtaTrigger.AfterGunSelect ? 0 : this.ctaTrigger;
                if (needed > 0 && this.targetsHit >= UnityEngine.Mathf.Min(needed, this.targetCount)) {
                    this.pendingEnd = 0.9;
                }
            },
            /*CFZAPlayable.OnTargetHit end.*/

            /*CFZAPlayable.ToggleZoom start.*/
            ToggleZoom: function () {
                if (this.selectedGun < 0 || this.ended) {
                    return;
                }
                this.zoomed = !this.zoomed;
                CFZASound.Play(this.clickClip, 0.7);
                this.guns[this.selectedGun].SetAds(this.zoomed);
                if (UnityEngine.MonoBehaviour.op_Inequality(this.zoomLabel, null)) {
                    this.zoomLabel.text = this.zoomed ? "BACK" : "ZOOM";
                }
            },
            /*CFZAPlayable.ToggleZoom end.*/

            /*CFZAPlayable.ShowEndCard start.*/
            ShowEndCard: function () {
                if (this.ended) {
                    return;
                }
                this.ended = true;
                this.pendingEnd = -1.0;
                if (this.zoomed && this.selectedGun >= 0) {
                    this.ToggleZoomOff();
                }
                // The PLAY NOW popup only shows after all targets are down. Any other CTA moment (choose gun,
                // target 1/2, time end) only adds the transparent full-screen catcher: a tap opens the store.
                var popup = this.selectedGun >= 0 && this.targetsHit >= this.targetCount;
                if (UnityEngine.Component.op_Inequality(this.endPanel, null)) {
                    this.endPanel.gameObject.SetActive(popup);
                }
                if (popup) {
                    this.SetFitted(this.endTitle, "PERFECT SHOT!", 780.0);
                    this.SetFitted(this.endSubtitle, "UNLOCK MORE GUNS", 780.0);
                    this.gameScreen.SetActive(false);
                } else {
                    if (UnityEngine.GameObject.op_Inequality(this.lookTutorial, null)) {
                        this.lookTutorial.SetActive(false);
                    }
                    if (UnityEngine.GameObject.op_Inequality(this.holdTutorial, null)) {
                        this.holdTutorial.SetActive(false);
                    }
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.holdRing, null)) {
                        this.holdRing.gameObject.SetActive(false);
                    }
                    if (UnityEngine.Component.op_Inequality(this.fireTutorial, null)) {
                        this.fireTutorial.gameObject.SetActive(false);
                    }
                }
                this.endCard.SetActive(true);
                this.endClock = 0.0;
                LunaController.GameEnded();
            },
            /*CFZAPlayable.ShowEndCard end.*/

            /*CFZAPlayable.ToggleZoomOff start.*/
            ToggleZoomOff: function () {
                this.zoomed = false;
                this.guns[this.selectedGun].SetAds(false);
            },
            /*CFZAPlayable.ToggleZoomOff end.*/

            /*CFZAPlayable.UpdateEndCard start.*/
            UpdateEndCard: function (dt) {
                this.endClock += dt;
                if (UnityEngine.Component.op_Inequality(this.endPanel, null)) {
                    var k = Math.max(0, Math.min(1, this.endClock / 0.3));
                    var s = (pc.math.lerp(0.4, 1.0, k) + Math.sin(k * UnityEngine.Mathf.PI) * 0.1) * (UnityEngine.Screen.width > UnityEngine.Screen.height ? 1.35 : 1.0);
                    this.endPanel.localScale = new pc.Vec3( s, s, 1.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.ctaRect, null)) {
                    var s1 = 1.0 + Math.sin(this.endClock * 6.0) * 0.07;
                    this.ctaRect.localScale = new pc.Vec3( s1, s1, 1.0 );
                }
                var fov = pc.math.lerp(this.gameCamera.fieldOfView, this.normalFov, dt * 6.0);
                this.gameCamera.fieldOfView = fov;
            },
            /*CFZAPlayable.UpdateEndCard end.*/

            /*CFZAPlayable.OpenStore start.*/
            OpenStore: function () {
                this.MarkStarted();
                CFZASound.Play(this.clickClip, 0.8);
                LunaController.InstallFullGame();
            },
            /*CFZAPlayable.OpenStore end.*/


        }
    });
    /*CFZAPlayable end.*/

    /*CFZASound start.*/
    /**
     * Luna-safe audio (ported from CFZA_V01 SoundFX): AudioSource pool played with clip + Play()
     (no PlayOneShot), BGM started on the first touch (browsers block audio before a gesture),
     Luna mute / pause events honoured.
     *
     * @public
     * @class CFZASound
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CFZASound", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null
            },
            methods: {
                /*CFZASound.Play:static start.*/
                Play: function (clip, volume) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(CFZASound.Instance, null)) {
                        CFZASound.Instance.PlayInternal(clip, volume);
                    }
                },
                /*CFZASound.Play:static end.*/


            }
        },
        fields: {
            voices: 0,
            musicVolume: 0,
            pool: null,
            music: null,
            musicClip: null,
            next: 0,
            musicStarted: false,
            unlocked: false,
            muted: false,
            paused: false
        },
        ctors: {
            init: function () {
                this.voices = 10;
                this.musicVolume = 0.4;
            }
        },
        methods: {
            /*CFZASound.Awake start.*/
            Awake: function () {
                CFZASound.Instance = this;
                this.pool = System.Array.init(UnityEngine.Mathf.Max(1, this.voices), null, UnityEngine.AudioSource);
                for (var i = 0; i < this.pool.length; i = (i + 1) | 0) {
                    var s = this.gameObject.AddComponent(UnityEngine.AudioSource);
                    s.playOnAwake = false;
                    s.loop = false;
                    s.spatialBlend = 0.0;
                    this.pool[i] = s;
                }
                this.music = this.gameObject.AddComponent(UnityEngine.AudioSource);
                this.music.playOnAwake = false;
                this.music.spatialBlend = 0.0;
                this.music.loop = true;

                Luna.Unity.LifeCycle.addOnMute(Bridge.fn.cacheBind(this, this.OnMute));
                Luna.Unity.LifeCycle.addOnUnmute(Bridge.fn.cacheBind(this, this.OnUnmute));
                Luna.Unity.LifeCycle.addOnPause(Bridge.fn.cacheBind(this, this.OnPause));
                Luna.Unity.LifeCycle.addOnResume(Bridge.fn.cacheBind(this, this.OnResume));
            },
            /*CFZASound.Awake end.*/

            /*CFZASound.OnDestroy start.*/
            OnDestroy: function () {
                Luna.Unity.LifeCycle.removeOnMute(Bridge.fn.cacheBind(this, this.OnMute));
                Luna.Unity.LifeCycle.removeOnUnmute(Bridge.fn.cacheBind(this, this.OnUnmute));
                Luna.Unity.LifeCycle.removeOnPause(Bridge.fn.cacheBind(this, this.OnPause));
                Luna.Unity.LifeCycle.removeOnResume(Bridge.fn.cacheBind(this, this.OnResume));
            },
            /*CFZASound.OnDestroy end.*/

            /*CFZASound.OnMute start.*/
            OnMute: function () {
                this.muted = true;
                UnityEngine.AudioListener.volume = 0.0;
            },
            /*CFZASound.OnMute end.*/

            /*CFZASound.OnUnmute start.*/
            OnUnmute: function () {
                this.muted = false;
                UnityEngine.AudioListener.volume = 1.0;
                this.TryStartMusic();
            },
            /*CFZASound.OnUnmute end.*/

            /*CFZASound.OnPause start.*/
            OnPause: function () {
                this.paused = true;
                if (UnityEngine.Component.op_Inequality(this.music, null)) {
                    this.music.Pause();
                }
            },
            /*CFZASound.OnPause end.*/

            /*CFZASound.OnResume start.*/
            OnResume: function () {
                this.paused = false;
                if (UnityEngine.Component.op_Inequality(this.music, null) && this.musicStarted && !this.muted) {
                    this.music.UnPause();
                }
                this.TryStartMusic();
            },
            /*CFZASound.OnResume end.*/

            /*CFZASound.PlayInternal start.*/
            PlayInternal: function (clip, volume) {
                if (clip == null || this.pool == null) {
                    return;
                }
                this.unlocked = true;
                var s = this.pool[this.next];
                this.next = (((this.next + 1) | 0)) % this.pool.length;
                s.Stop();
                s.clip = clip;
                s.volume = Math.max(0, Math.min(1, volume));
                s.Play();
                this.TryStartMusic();
            },
            /*CFZASound.PlayInternal end.*/

            /*CFZASound.SetMusic start.*/
            SetMusic: function (clip) {
                if (Bridge.referenceEquals(clip, this.musicClip)) {
                    return;
                }
                this.musicClip = clip;
                if (this.musicStarted && UnityEngine.Component.op_Inequality(this.music, null)) {
                    this.music.Stop();
                    this.musicStarted = false;
                }
                this.TryStartMusic();
            },
            /*CFZASound.SetMusic end.*/

            /*CFZASound.TryStartMusic start.*/
            TryStartMusic: function () {
                if (this.musicStarted || this.musicClip == null || UnityEngine.Component.op_Equality(this.music, null) || !this.unlocked || this.muted) {
                    return;
                }
                this.music.clip = this.musicClip;
                this.music.volume = this.musicVolume;
                this.music.loop = true;
                this.music.Play();
                this.musicStarted = true;
            },
            /*CFZASound.TryStartMusic end.*/

            /*CFZASound.Update start.*/
            Update: function () {
                if (!this.unlocked && (UnityEngine.Input.GetMouseButtonDown(0) || UnityEngine.Input.touchCount > 0)) {
                    this.unlocked = true;
                    this.TryStartMusic();
                }
                if (this.musicStarted && UnityEngine.Component.op_Inequality(this.music, null) && !this.music.isPlaying && !this.muted && !this.paused) {
                    this.music.Play();
                }
            },
            /*CFZASound.Update end.*/


        }
    });
    /*CFZASound end.*/

    /*CFZATarget start.*/
    /**
     * Minecraft target block on a stack of oak planks. When hit the whole stack tips over backwards
     (pivot = back bottom edge) and a few block chips pop out.
     *
     * @public
     * @class CFZATarget
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CFZATarget", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            fallRoot: null,
            chipMaterial: null,
            fallTime: 0,
            fallClip: null,
            hit: false
        },
        props: {
            IsHit: {
                get: function () {
                    return this.hit;
                }
            }
        },
        ctors: {
            init: function () {
                this.fallTime = 0.55;
            }
        },
        methods: {
            /*CFZATarget.SetFallRoot start.*/
            SetFallRoot: function (value) {
                this.fallRoot = value;
            },
            /*CFZATarget.SetFallRoot end.*/

            /*CFZATarget.SetChipMaterial start.*/
            SetChipMaterial: function (value) {
                this.chipMaterial = value;
            },
            /*CFZATarget.SetChipMaterial end.*/

            /*CFZATarget.SetFallClip start.*/
            SetFallClip: function (value) {
                this.fallClip = value;
            },
            /*CFZATarget.SetFallClip end.*/

            /*CFZATarget.Hit start.*/
            Hit: function (point) {
                if (this.hit) {
                    return false;
                }
                this.hit = true;
                if (UnityEngine.Component.op_Inequality(this.fallRoot, null)) {
                    this.StartCoroutine$1(this.Fall());
                }
                if (this.chipMaterial != null) {
                    this.StartCoroutine$1(this.Chips(point));
                }
                return true;
            },
            /*CFZATarget.Hit end.*/

            /*CFZATarget.Fall start.*/
            Fall: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    start,
                    t,
                    k,
                    angle,
                    b,
                    angle1,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    // small push back first, then gravity-like tip over with a little bounce
                                        start = this.fallRoot.localRotation.$clone();
                                        t = 0.0;
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( t < this.fallTime ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    t += UnityEngine.Time.deltaTime;
                                        k = Math.max(0, Math.min(1, t / this.fallTime));
                                        angle = 90.0 * k * k;
                                        this.fallRoot.localRotation = start.clone().mul( new pc.Quat().setFromEulerAngles_Unity( angle, 0.0, 0.0 ) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 4: {
                                    this.PlayFallSound(); // thud when the stack hits the ground
                                        b = 0.0;
                                    $step = 5;
                                    continue;
                                }
                                case 5: {
                                    if ( b < 0.25 ) {
                                            $step = 6;
                                            continue;
                                        } 
                                        $step = 8;
                                        continue;
                                }
                                case 6: {
                                    b += UnityEngine.Time.deltaTime;
                                        angle1 = 90.0 - Math.sin(Math.max(0, Math.min(1, b / 0.25)) * UnityEngine.Mathf.PI) * 9.0;
                                        this.fallRoot.localRotation = start.clone().mul( new pc.Quat().setFromEulerAngles_Unity( angle1, 0.0, 0.0 ) );
                                        $enumerator.current = null;
                                        $step = 7;
                                        return true;
                                }
                                case 7: {
                                    
                                        $step = 5;
                                        continue;
                                }
                                case 8: {
                                    this.fallRoot.localRotation = start.clone().mul( new pc.Quat().setFromEulerAngles_Unity( 90.0, 0.0, 0.0 ) );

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
            /*CFZATarget.Fall end.*/

            /*CFZATarget.PlayFallSound start.*/
            PlayFallSound: function () {
                CFZASound.Play(this.fallClip, 0.9);
            },
            /*CFZATarget.PlayFallSound end.*/

            /*CFZATarget.Chips start.*/
            Chips: function (point) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    count,
                    chips,
                    velocity,
                    go,
                    t,
                    dt,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    count = 8;
                                        chips = System.Array.init(count, null, UnityEngine.Transform);
                                        velocity = System.Array.init(count, function (){
                                            return new UnityEngine.Vector3();
                                        }, UnityEngine.Vector3);
                                        for (var i = 0; i < count; i = (i + 1) | 0) {
                                            go = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube);
                                            UnityEngine.Object.Destroy(go.GetComponent(UnityEngine.Collider));
                                            go.GetComponent(UnityEngine.Renderer).sharedMaterial = this.chipMaterial;
                                            go.transform.position = point.$clone();
                                            go.transform.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( UnityEngine.Random.Range$1(0.08, 0.14) );
                                            go.transform.rotation = UnityEngine.Random.rotation.$clone();
                                            chips[i] = go.transform;
                                            velocity[i] = new pc.Vec3( UnityEngine.Random.Range$1(-2.2, 2.2), UnityEngine.Random.Range$1(2.0, 4.5), UnityEngine.Random.Range$1(-2.5, 0.5) );
                                        }
                                        t = 0.0;
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( t < 0.8 ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    dt = UnityEngine.Time.deltaTime;
                                        t += dt;
                                        for (var i1 = 0; i1 < count; i1 = (i1 + 1) | 0) {
                                            velocity[i1] = velocity[i1].$clone().add( pc.Vec3.DOWN.clone().clone().scale( 12.0 ).clone().scale( dt ) );
                                            chips[i1].position = chips[i1].position.$clone().add( velocity[i1].$clone().clone().scale( dt ) );
                                            chips[i1].localScale = pc.Vec3.moveTowards( chips[i1].localScale, pc.Vec3.ZERO.clone(), dt * 0.15 );
                                        }
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 4: {
                                    for (var i2 = 0; i2 < count; i2 = (i2 + 1) | 0) {
                                            UnityEngine.MonoBehaviour.Destroy(chips[i2].gameObject);
                                        }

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
            /*CFZATarget.Chips end.*/


        }
    });
    /*CFZATarget end.*/

    /*CFZAViewModel start.*/
    /**
     * First-person gun + two Minecraft arms. Handles idle sway, recoil kick, ADS (zoom) pose and muzzle flash.
     *
     * @public
     * @class CFZAViewModel
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("CFZAViewModel", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            automatic: false,
            fireInterval: 0,
            hipPosition: null,
            hipEuler: null,
            adsPosition: null,
            adsEuler: null,
            recoilOffset: null,
            recoilPitch: 0,
            shake: 0,
            muzzleFlash: null,
            spinner: null,
            tracerMaterial: null,
            layoutOffset: null,
            tracerWidth: 0,
            spinSpeed: 0,
            baseFov: 0,
            kick: 0,
            flashTimer: 0,
            adsT: 0,
            clock: 0,
            spin: 0,
            ads: false,
            flashScale: null,
            cam: null,
            tracers: null,
            tracerLife: null,
            nextTracer: 0
        },
        ctors: {
            init: function () {
                this.hipPosition = new UnityEngine.Vector3();
                this.hipEuler = new UnityEngine.Vector3();
                this.adsPosition = new UnityEngine.Vector3();
                this.adsEuler = new UnityEngine.Vector3();
                this.recoilOffset = new UnityEngine.Vector3();
                this.layoutOffset = new UnityEngine.Vector3();
                this.flashScale = new UnityEngine.Vector3();
                this.fireInterval = 0.32;
                this.recoilOffset = new pc.Vec3( 0.0, 0.025, -0.07 );
                this.recoilPitch = -10.0;
                this.shake = 0.0;
                this.tracerWidth = 0.02;
                this.spinSpeed = 1440.0;
                this.baseFov = 60.0;
                this.flashScale = new pc.Vec3( 1, 1, 1 );
            }
        },
        methods: {
            /*CFZAViewModel.Awake start.*/
            Awake: function () {
                this.cam = this.GetComponentInParent(UnityEngine.Camera);
                if (UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    this.flashScale = this.muzzleFlash.transform.localScale.$clone();
                    this.muzzleFlash.SetActive(false);
                }
                this.transform.localPosition = this.hipPosition.$clone();
                this.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( this.hipEuler.x, this.hipEuler.y, this.hipEuler.z );
                if (this.tracerMaterial != null) {
                    this.tracers = System.Array.init(6, null, UnityEngine.Transform);
                    this.tracerLife = System.Array.init(6, 0, System.Single);
                    for (var i = 0; i < this.tracers.length; i = (i + 1) | 0) {
                        var go = UnityEngine.GameObject.CreatePrimitive(UnityEngine.PrimitiveType.Cube);
                        UnityEngine.Object.Destroy(go.GetComponent(UnityEngine.Collider));
                        go.name = "Tracer " + i;
                        go.GetComponent(UnityEngine.Renderer).sharedMaterial = this.tracerMaterial;
                        go.SetActive(false);
                        this.tracers[i] = go.transform;
                    }
                }
            },
            /*CFZAViewModel.Awake end.*/

            /*CFZAViewModel.SetAds start.*/
            SetAds: function (value) {
                this.ads = value;
            },
            /*CFZAViewModel.SetAds end.*/

            /*CFZAViewModel.Fire start.*/
            Fire: function () {
                this.Fire$2(pc.Vec3.ZERO.clone(), false);
            },
            /*CFZAViewModel.Fire end.*/

            /*CFZAViewModel.Fire$1 start.*/
            Fire$1: function (target) {
                this.Fire$2(target, true);
            },
            /*CFZAViewModel.Fire$1 end.*/

            /*CFZAViewModel.Fire$2 start.*/
            Fire$2: function (target, withTracer) {
                if (withTracer && this.tracers != null && UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    // bullet streak from the muzzle to where the crosshair ray landed
                    var from = this.muzzleFlash.transform.position.$clone();
                    var dir = target.$clone().sub( from );
                    var len = UnityEngine.Mathf.Min(dir.length(), 60.0);
                    if (len > 0.5) {
                        var t = this.tracers[this.nextTracer];
                        this.tracerLife[this.nextTracer] = 0.06;
                        this.nextTracer = (((this.nextTracer + 1) | 0)) % this.tracers.length;
                        var shown = UnityEngine.Mathf.Min(len, this.automatic ? 6.0 : 9.0);
                        var start = UnityEngine.Random.Range$1(0.3, 1.2);
                        t.position = from.$clone().add( dir.clone().normalize().$clone().clone().scale( (start + shown * 0.5) ) );
                        t.rotation = new pc.Quat().lookRotation( dir, pc.Vec3.UP );
                        t.localScale = new pc.Vec3( this.tracerWidth, this.tracerWidth, shown );
                        t.gameObject.SetActive(true);
                    }
                }
                this.kick = 1.0;
                this.flashTimer = this.automatic ? 0.04 : 0.06;
                this.spin = 1.0;
                if (UnityEngine.GameObject.op_Equality(this.muzzleFlash, null)) {
                    return;
                }
                this.muzzleFlash.SetActive(true);
                this.muzzleFlash.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, UnityEngine.Random.Range$1(0.0, 360.0) );
                this.muzzleFlash.transform.localScale = this.flashScale.$clone().clone().scale( UnityEngine.Random.Range$1(0.85, 1.2) );
            },
            /*CFZAViewModel.Fire$2 end.*/

            /*CFZAViewModel.Update start.*/
            Update: function () {
                var dt = UnityEngine.Time.deltaTime;
                this.clock += dt;
                this.adsT = UnityEngine.Mathf.MoveTowards(this.adsT, this.ads ? 1.0 : 0.0, dt * 5.0);
                this.kick = UnityEngine.Mathf.MoveTowards(this.kick, 0.0, dt * (this.automatic ? 12.0 : 6.0));
                var a = this.adsT * this.adsT * (3.0 - 2.0 * this.adsT);

                var pos = new pc.Vec3().lerp( this.hipPosition, this.adsPosition, a );
                var rot = new pc.Quat().slerpUnclamped( new pc.Quat().setFromEulerAngles_Unity( this.hipEuler.x, this.hipEuler.y, this.hipEuler.z ), new pc.Quat().setFromEulerAngles_Unity( this.adsEuler.x, this.adsEuler.y, this.adsEuler.z ), pc.math.clamp( a, 0, 1 ) );
                var idle = 1.0 - a * 0.8;
                pos = pos.$clone().add( new pc.Vec3( Math.sin(this.clock * 1.3) * 0.004, Math.sin(this.clock * 2.6) * 0.003, 0.0 ).clone().scale( idle ) );
                pos = pos.$clone().add( this.layoutOffset.$clone().clone().scale( (1.0 - a) ) );
                pos = pos.$clone().add( this.recoilOffset.$clone().clone().scale( this.kick ) );
                if (this.shake > 0.0 && this.kick > 0.0) {
                    pos = pos.$clone().add( UnityEngine.Random.insideUnitSphere.$clone().clone().scale( this.shake ).clone().scale( this.kick ) );
                }
                rot = rot.clone().mul( new pc.Quat().setFromEulerAngles_Unity( this.recoilPitch * this.kick, 0.0, 0.0 ) );
                // zoom compensation: squashing the view model on the screen axes (x, y) by the FOV ratio
                // projects it like at baseFov, so zooming does not blow the gun + arms up on screen
                var k = 1.0;
                if (UnityEngine.Component.op_Inequality(this.cam, null) && this.baseFov > 1.0) {
                    k = Math.tan(this.cam.fieldOfView * 0.5 * UnityEngine.Mathf.Deg2Rad) / Math.tan(this.baseFov * 0.5 * UnityEngine.Mathf.Deg2Rad);
                }
                this.transform.localPosition = new pc.Vec3( pos.x * k, pos.y * k, pos.z );
                this.transform.localRotation = rot.$clone();
                this.transform.localScale = new pc.Vec3( k, k, 1.0 );

                if (UnityEngine.Component.op_Inequality(this.spinner, null) && this.spin > 0.0) {
                    this.spin = UnityEngine.Mathf.MoveTowards(this.spin, 0.0, dt * 1.5);
                    this.spinner.Rotate(0.0, 0.0, this.spinSpeed * this.spin * dt, UnityEngine.Space.Self);
                }
                if (this.tracers != null) {
                    for (var i = 0; i < this.tracers.length; i = (i + 1) | 0) {
                        if (this.tracerLife[i] <= 0.0) {
                            continue;
                        }
                        this.tracerLife[i] -= dt;
                        this.tracers[i].position = this.tracers[i].position.$clone().add( this.tracers[i].forward.$clone().clone().scale( 90.0 ).clone().scale( dt ) );
                        if (this.tracerLife[i] <= 0.0) {
                            this.tracers[i].gameObject.SetActive(false);
                        }
                    }
                }
                if (this.flashTimer > 0.0) {
                    this.flashTimer -= dt;
                    if (this.flashTimer <= 0.0 && UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                        this.muzzleFlash.SetActive(false);
                    }
                }
            },
            /*CFZAViewModel.Update end.*/


        },
        overloads: {
            "Fire(Vector3)": "Fire$1",
            "Fire(Vector3, bool)": "Fire$2"
        }
    });
    /*CFZAViewModel end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*LunaController start.*/
    /**
     * Values exposed in the Luna Playground (all in the default section).
     *
     * @public
     * @class LunaController
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null,
                started: false,
                ended: false
            },
            methods: {
                /*LunaController.GameStarted:static start.*/
                GameStarted: function () {
                    if (LunaController.started) {
                        return;
                    }
                    LunaController.started = true;
                    Luna.Unity.LifeCycle.GameStarted();
                },
                /*LunaController.GameStarted:static end.*/

                /*LunaController.GameEnded:static start.*/
                /**
                 * End card shown.
                 *
                 * @static
                 * @public
                 * @this LunaController
                 * @memberof LunaController
                 * @return  {void}
                 */
                GameEnded: function () {
                    LunaController.GameStarted();
                    if (LunaController.ended) {
                        return;
                    }
                    LunaController.ended = true;
                    Luna.Unity.LifeCycle.GameEnded();
                },
                /*LunaController.GameEnded:static end.*/

                /*LunaController.InstallFullGame:static start.*/
                /**
                 * CTA tapped: open the store.
                 *
                 * @static
                 * @public
                 * @this LunaController
                 * @memberof LunaController
                 * @return  {void}
                 */
                InstallFullGame: function () {
                    LunaController.GameStarted();
                    Luna.Unity.Playable.InstallFullGame();
                },
                /*LunaController.InstallFullGame:static end.*/


            }
        },
        fields: {
            timeEnd: 0,
            card1Video: null,
            card2Video: null,
            ctaOnCardClick: false,
            ctaAfter: 0,
            backgroundMusic: null
        },
        ctors: {
            init: function () {
                this.timeEnd = 40.0;
                this.ctaOnCardClick = false;
                this.ctaAfter = 3;
            }
        },
        methods: {
            /*LunaController.Awake start.*/
            Awake: function () {
                LunaController.Instance = this;
                LunaController.started = false;
                LunaController.ended = false;
            },
            /*LunaController.Awake end.*/


        }
    });
    /*LunaController end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["UnityEngine.EventSystems","System","UnityEngine","UnityEngine.UI","UnityEngine.Video","System.Collections","System.Collections.Generic"];

    /*CFZAAimInput start.*/
    $m("CFZAAimInput", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":2,"n":"SetPlayable","t":8,"pi":[{"n":"value","pt":CFZAPlayable,"ps":0}],"sn":"SetPlayable","rt":$n[1].Void,"p":[CFZAPlayable]},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"playable","t":4,"rt":CFZAPlayable,"sn":"playable"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"tapThreshold","t":4,"rt":$n[1].Single,"sn":"tapThreshold","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"travelled","t":4,"rt":$n[1].Single,"sn":"travelled","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*CFZAAimInput end.*/

    /*CFZAHoldButton start.*/
    $m("CFZAHoldButton", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[1].Void},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":2,"n":"OnPointerExit","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnPointerExit","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"eventData","pt":$n[0].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[1].Void,"p":[$n[0].PointerEventData]},{"a":1,"n":"Release","t":8,"sn":"Release","rt":$n[1].Void},{"a":2,"n":"Held","t":16,"rt":$n[1].Boolean,"g":{"a":2,"n":"get_Held","t":8,"rt":$n[1].Boolean,"fg":"Held","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"Held"},{"a":2,"n":"OnPressed","t":4,"rt":Function,"sn":"OnPressed"},{"a":1,"n":"baseScale","t":4,"rt":$n[2].Vector3,"sn":"baseScale"},{"a":1,"n":"held","t":4,"rt":$n[1].Boolean,"sn":"held","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*CFZAHoldButton end.*/

    /*CFZAOrientation start.*/
    $m("CFZAOrientation", function () { return {"nested":[CFZAOrientation.Layout],"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Apply","t":8,"sn":"Apply","rt":$n[1].Void},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"Capture","t":8,"sn":"Capture","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"IsLandscape","t":16,"rt":$n[1].Boolean,"g":{"a":2,"n":"get_IsLandscape","t":8,"rt":$n[1].Boolean,"fg":"IsLandscape","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsLandscape"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"guns","t":4,"rt":System.Array.type(CFZAViewModel),"sn":"guns"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"landscapeGunOffsets","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"landscapeGunOffsets"},{"a":1,"n":"lastH","t":4,"rt":$n[1].Int32,"sn":"lastH","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastW","t":4,"rt":$n[1].Int32,"sn":"lastW","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"layouts","t":4,"rt":System.Array.type(CFZAOrientation.Layout),"sn":"layouts"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"scaler","t":4,"rt":$n[3].CanvasScaler,"sn":"scaler"}]}; }, $n);
    /*CFZAOrientation end.*/

    /*CFZAOrientation+Layout start.*/
    $m("CFZAOrientation.Layout", function () { return {"td":CFZAOrientation,"att":1057026,"a":2,"at":[new System.SerializableAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"captured","t":4,"rt":$n[1].Boolean,"sn":"captured","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"landscapePosition","t":4,"rt":$n[2].Vector2,"sn":"landscapePosition"},{"a":2,"n":"landscapeScale","t":4,"rt":$n[1].Single,"sn":"landscapeScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"portraitPosition","t":4,"rt":$n[2].Vector2,"sn":"portraitPosition"},{"a":2,"n":"portraitScale","t":4,"rt":$n[2].Vector3,"sn":"portraitScale"},{"a":2,"n":"target","t":4,"rt":$n[2].RectTransform,"sn":"target"}]}; }, $n);
    /*CFZAOrientation+Layout end.*/

    /*CFZACtaTrigger start.*/
    $m("CFZACtaTrigger", function () { return {"att":257,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"AfterGunSelect","is":true,"t":4,"rt":CFZACtaTrigger,"sn":"AfterGunSelect","box":function ($v) { return Bridge.box($v, CFZACtaTrigger, System.Enum.toStringFn(CFZACtaTrigger));}},{"a":2,"n":"AfterTarget1","is":true,"t":4,"rt":CFZACtaTrigger,"sn":"AfterTarget1","box":function ($v) { return Bridge.box($v, CFZACtaTrigger, System.Enum.toStringFn(CFZACtaTrigger));}},{"a":2,"n":"AfterTarget2","is":true,"t":4,"rt":CFZACtaTrigger,"sn":"AfterTarget2","box":function ($v) { return Bridge.box($v, CFZACtaTrigger, System.Enum.toStringFn(CFZACtaTrigger));}},{"a":2,"n":"AfterTarget3","is":true,"t":4,"rt":CFZACtaTrigger,"sn":"AfterTarget3","box":function ($v) { return Bridge.box($v, CFZACtaTrigger, System.Enum.toStringFn(CFZACtaTrigger));}}]}; }, $n);
    /*CFZACtaTrigger end.*/

    /*CFZAPlayable start.*/
    $m("CFZAPlayable", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"ApplyLunaSettings","t":8,"sn":"ApplyLunaSettings","rt":$n[1].Void},{"a":2,"n":"ChooseDesertEagle","t":8,"sn":"ChooseDesertEagle","rt":$n[1].Void},{"a":1,"n":"ChooseGun","t":8,"pi":[{"n":"card","pt":$n[1].Int32,"ps":0}],"sn":"ChooseGun","rt":$n[1].Void,"p":[$n[1].Int32]},{"a":2,"n":"ChooseMinigun","t":8,"sn":"ChooseMinigun","rt":$n[1].Void},{"a":2,"n":"FireAtScreenCenter","t":8,"sn":"FireAtScreenCenter","rt":$n[1].Void},{"a":2,"n":"FireAtScreenPoint","t":8,"pi":[{"n":"screenPoint","pt":$n[2].Vector2,"ps":0}],"sn":"FireAtScreenPoint","rt":$n[1].Void,"p":[$n[2].Vector2]},{"a":2,"n":"Look","t":8,"pi":[{"n":"screenDelta","pt":$n[2].Vector2,"ps":0}],"sn":"Look","rt":$n[1].Void,"p":[$n[2].Vector2]},{"a":1,"n":"MarkStarted","t":8,"sn":"MarkStarted","rt":$n[1].Void},{"a":1,"n":"OnFirePressed","t":8,"sn":"OnFirePressed","rt":$n[1].Void},{"a":1,"n":"OnTargetHit","t":8,"sn":"OnTargetHit","rt":$n[1].Void},{"a":2,"n":"OpenStore","t":8,"sn":"OpenStore","rt":$n[1].Void},{"a":1,"n":"PlayVideo","t":8,"pi":[{"n":"vp","pt":$n[4].VideoPlayer,"ps":0},{"n":"clip","pt":$n[4].VideoClip,"ps":1}],"sn":"PlayVideo","rt":$n[5].IEnumerator,"p":[$n[4].VideoPlayer,$n[4].VideoClip]},{"a":1,"n":"SetFitted","t":8,"pi":[{"n":"label","pt":$n[3].Text,"ps":0},{"n":"value","pt":$n[1].String,"ps":1},{"n":"maxWidth","pt":$n[1].Single,"ps":2}],"sn":"SetFitted","rt":$n[1].Void,"p":[$n[3].Text,$n[1].String,$n[1].Single]},{"a":1,"n":"SetTutorialStage","t":8,"pi":[{"n":"stage","pt":$n[1].Int32,"ps":0}],"sn":"SetTutorialStage","rt":$n[1].Void,"p":[$n[1].Int32]},{"a":1,"n":"Shoot","t":8,"pi":[{"n":"ray","pt":$n[2].Ray,"ps":0}],"sn":"Shoot","rt":$n[1].Void,"p":[$n[2].Ray]},{"a":1,"n":"ShowEndCard","t":8,"sn":"ShowEndCard","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"StartVideo","t":8,"pi":[{"n":"card","pt":$n[1].Int32,"ps":0}],"sn":"StartVideo","rt":$n[1].Void,"p":[$n[1].Int32]},{"a":2,"n":"ToggleZoom","t":8,"sn":"ToggleZoom","rt":$n[1].Void},{"a":1,"n":"ToggleZoomOff","t":8,"sn":"ToggleZoomOff","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":1,"n":"UpdateEndCard","t":8,"pi":[{"n":"dt","pt":$n[1].Single,"ps":0}],"sn":"UpdateEndCard","rt":$n[1].Void,"p":[$n[1].Single]},{"a":1,"n":"UpdateGame","t":8,"pi":[{"n":"dt","pt":$n[1].Single,"ps":0}],"sn":"UpdateGame","rt":$n[1].Void,"p":[$n[1].Single]},{"a":1,"n":"UpdateSelection","t":8,"pi":[{"n":"dt","pt":$n[1].Single,"ps":0}],"sn":"UpdateSelection","rt":$n[1].Void,"p":[$n[1].Single]},{"a":1,"n":"baseEuler","t":4,"rt":$n[2].Vector3,"sn":"baseEuler"},{"a":1,"n":"baseFont","t":4,"rt":$n[6].Dictionary$2(UnityEngine.UI.Text,System.Int32),"sn":"baseFont","ro":true},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"borderFlash","t":4,"rt":$n[2].Color,"sn":"borderFlash"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"borderIdle","t":4,"rt":$n[2].Color,"sn":"borderIdle"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cardBorders","t":4,"rt":System.Array.type(UnityEngine.UI.Image),"sn":"cardBorders"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cardButtons","t":4,"rt":System.Array.type(UnityEngine.UI.Button),"sn":"cardButtons"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cardPlayers","t":4,"rt":System.Array.type(UnityEngine.Video.VideoPlayer),"sn":"cardPlayers"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cardVideos","t":4,"rt":System.Array.type(UnityEngine.UI.RawImage),"sn":"cardVideos"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cards","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"cards"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"clickClip","t":4,"rt":$n[2].AudioClip,"sn":"clickClip"},{"a":1,"n":"clock","t":4,"rt":$n[1].Single,"sn":"clock","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"crossTimer","t":4,"rt":$n[1].Single,"sn":"crossTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"crosshair","t":4,"rt":$n[3].Image,"sn":"crosshair"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ctaButton","t":4,"rt":$n[3].Button,"sn":"ctaButton"},{"a":1,"n":"ctaOnCardClick","t":4,"rt":$n[1].Boolean,"sn":"ctaOnCardClick","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ctaRect","t":4,"rt":$n[2].RectTransform,"sn":"ctaRect"},{"at":[new UnityEngine.HeaderAttribute("Playable variant"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ctaTrigger","t":4,"rt":CFZACtaTrigger,"sn":"ctaTrigger","box":function ($v) { return Bridge.box($v, CFZACtaTrigger, System.Enum.toStringFn(CFZACtaTrigger));}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"defaultMusic","t":4,"rt":$n[2].AudioClip,"sn":"defaultMusic"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"defaultVideos","t":4,"rt":System.Array.type(UnityEngine.Video.VideoClip),"sn":"defaultVideos"},{"a":1,"n":"dragTotal","t":4,"rt":$n[1].Single,"sn":"dragTotal","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("End card / CTA"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endCard","t":4,"rt":$n[2].GameObject,"sn":"endCard"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endCardTap","t":4,"rt":$n[3].Button,"sn":"endCardTap"},{"a":1,"n":"endClock","t":4,"rt":$n[1].Single,"sn":"endClock","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endPanel","t":4,"rt":$n[2].RectTransform,"sn":"endPanel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endSubtitle","t":4,"rt":$n[3].Text,"sn":"endSubtitle"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endTitle","t":4,"rt":$n[3].Text,"sn":"endTitle"},{"a":1,"n":"ended","t":4,"rt":$n[1].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fireButton","t":4,"rt":CFZAHoldButton,"sn":"fireButton"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fireTutorial","t":4,"rt":$n[2].RectTransform,"sn":"fireTutorial"},{"a":1,"n":"firedOnce","t":4,"rt":$n[1].Boolean,"sn":"firedOnce","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"gameCamera","t":4,"rt":$n[2].Camera,"sn":"gameCamera"},{"at":[new UnityEngine.HeaderAttribute("Gameplay"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"gameScreen","t":4,"rt":$n[2].GameObject,"sn":"gameScreen"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"gunIcons","t":4,"rt":System.Array.type(UnityEngine.Sprite),"sn":"gunIcons"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"guns","t":4,"rt":System.Array.type(CFZAViewModel),"sn":"guns"},{"a":1,"n":"highlightClock","t":4,"rt":$n[1].Single,"sn":"highlightClock","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"highlightTime","t":4,"rt":$n[1].Single,"sn":"highlightTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"highlighted","t":4,"rt":$n[1].Int32,"sn":"highlighted","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hintText","t":4,"rt":$n[3].Text,"sn":"hintText"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hitClip","t":4,"rt":$n[2].AudioClip,"sn":"hitClip"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"holdNeeded","t":4,"rt":$n[1].Single,"sn":"holdNeeded","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"holdRing","t":4,"rt":$n[3].Image,"sn":"holdRing"},{"a":1,"n":"holdTime","t":4,"rt":$n[1].Single,"sn":"holdTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"holdTutorial","t":4,"rt":$n[2].GameObject,"sn":"holdTutorial"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hotbarIcon","t":4,"rt":$n[3].Image,"sn":"hotbarIcon"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"instruction","t":4,"rt":$n[3].Text,"sn":"instruction"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"landscapeCardScale","t":4,"rt":$n[1].Single,"sn":"landscapeCardScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"lookHand","t":4,"rt":$n[2].RectTransform,"sn":"lookHand"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"lookSpeed","t":4,"rt":$n[1].Single,"sn":"lookSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"lookTutorial","t":4,"rt":$n[2].GameObject,"sn":"lookTutorial"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"lookTutorialDrag","t":4,"rt":$n[1].Single,"sn":"lookTutorialDrag","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"nextShot","t":4,"rt":$n[1].Single,"sn":"nextShot","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"normalFov","t":4,"rt":$n[1].Single,"sn":"normalFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"pendingEnd","t":4,"rt":$n[1].Single,"sn":"pendingEnd","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"pitch","t":4,"rt":$n[1].Single,"sn":"pitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"pitchDownLimit","t":4,"rt":$n[1].Single,"sn":"pitchDownLimit","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"pitchUpLimit","t":4,"rt":$n[1].Single,"sn":"pitchUpLimit","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"pointerHand","t":4,"rt":$n[2].RectTransform,"sn":"pointerHand"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"progressText","t":4,"rt":$n[3].Text,"sn":"progressText"},{"a":1,"n":"selectedGun","t":4,"rt":$n[1].Int32,"sn":"selectedGun","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.HeaderAttribute("Gun selection"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"selectionScreen","t":4,"rt":$n[2].GameObject,"sn":"selectionScreen"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"shotClips","t":4,"rt":System.Array.type(UnityEngine.AudioClip),"sn":"shotClips"},{"a":1,"n":"started","t":4,"rt":$n[1].Boolean,"sn":"started","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"targetCount","t":4,"rt":$n[1].Int32,"sn":"targetCount","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"targetsHit","t":4,"rt":$n[1].Int32,"sn":"targetsHit","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"timeEnd","t":4,"rt":$n[1].Single,"sn":"timeEnd","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"tutorialStage","t":4,"rt":$n[1].Int32,"sn":"tutorialStage","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"yaw","t":4,"rt":$n[1].Single,"sn":"yaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"yawLimit","t":4,"rt":$n[1].Single,"sn":"yawLimit","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"zoomButton","t":4,"rt":$n[3].Button,"sn":"zoomButton"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"zoomFov","t":4,"rt":$n[1].Single,"sn":"zoomFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"zoomLabel","t":4,"rt":$n[3].Text,"sn":"zoomLabel"},{"a":1,"n":"zoomed","t":4,"rt":$n[1].Boolean,"sn":"zoomed","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*CFZAPlayable end.*/

    /*CFZASound start.*/
    $m("CFZASound", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[1].Void},{"a":1,"n":"OnMute","t":8,"sn":"OnMute","rt":$n[1].Void},{"a":1,"n":"OnPause","t":8,"sn":"OnPause","rt":$n[1].Void},{"a":1,"n":"OnResume","t":8,"sn":"OnResume","rt":$n[1].Void},{"a":1,"n":"OnUnmute","t":8,"sn":"OnUnmute","rt":$n[1].Void},{"a":2,"n":"Play","is":true,"t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0},{"n":"volume","pt":$n[1].Single,"ps":1}],"sn":"Play","rt":$n[1].Void,"p":[$n[2].AudioClip,$n[1].Single]},{"a":1,"n":"PlayInternal","t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0},{"n":"volume","pt":$n[1].Single,"ps":1}],"sn":"PlayInternal","rt":$n[1].Void,"p":[$n[2].AudioClip,$n[1].Single]},{"a":2,"n":"SetMusic","t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0}],"sn":"SetMusic","rt":$n[1].Void,"p":[$n[2].AudioClip]},{"a":1,"n":"TryStartMusic","t":8,"sn":"TryStartMusic","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"Instance","is":true,"t":16,"rt":CFZASound,"g":{"a":2,"n":"get_Instance","t":8,"rt":CFZASound,"fg":"Instance","is":true},"s":{"a":1,"n":"set_Instance","t":8,"p":[CFZASound],"rt":$n[1].Void,"fs":"Instance","is":true},"fn":"Instance"},{"a":1,"n":"music","t":4,"rt":$n[2].AudioSource,"sn":"music"},{"a":1,"n":"musicClip","t":4,"rt":$n[2].AudioClip,"sn":"musicClip"},{"a":1,"n":"musicStarted","t":4,"rt":$n[1].Boolean,"sn":"musicStarted","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"musicVolume","t":4,"rt":$n[1].Single,"sn":"musicVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"muted","t":4,"rt":$n[1].Boolean,"sn":"muted","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"next","t":4,"rt":$n[1].Int32,"sn":"next","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"paused","t":4,"rt":$n[1].Boolean,"sn":"paused","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"pool","t":4,"rt":System.Array.type(UnityEngine.AudioSource),"sn":"pool"},{"a":1,"n":"unlocked","t":4,"rt":$n[1].Boolean,"sn":"unlocked","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"voices","t":4,"rt":$n[1].Int32,"sn":"voices","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"backing":true,"n":"<Instance>k__BackingField","is":true,"t":4,"rt":CFZASound,"sn":"Instance"}]}; }, $n);
    /*CFZASound end.*/

    /*CFZATarget start.*/
    $m("CFZATarget", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Chips","t":8,"pi":[{"n":"point","pt":$n[2].Vector3,"ps":0}],"sn":"Chips","rt":$n[5].IEnumerator,"p":[$n[2].Vector3]},{"a":1,"n":"Fall","t":8,"sn":"Fall","rt":$n[5].IEnumerator},{"a":2,"n":"Hit","t":8,"pi":[{"n":"point","pt":$n[2].Vector3,"ps":0}],"sn":"Hit","rt":$n[1].Boolean,"p":[$n[2].Vector3],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"PlayFallSound","t":8,"sn":"PlayFallSound","rt":$n[1].Void},{"a":2,"n":"SetChipMaterial","t":8,"pi":[{"n":"value","pt":$n[2].Material,"ps":0}],"sn":"SetChipMaterial","rt":$n[1].Void,"p":[$n[2].Material]},{"a":2,"n":"SetFallClip","t":8,"pi":[{"n":"value","pt":$n[2].AudioClip,"ps":0}],"sn":"SetFallClip","rt":$n[1].Void,"p":[$n[2].AudioClip]},{"a":2,"n":"SetFallRoot","t":8,"pi":[{"n":"value","pt":$n[2].Transform,"ps":0}],"sn":"SetFallRoot","rt":$n[1].Void,"p":[$n[2].Transform]},{"a":2,"n":"IsHit","t":16,"rt":$n[1].Boolean,"g":{"a":2,"n":"get_IsHit","t":8,"rt":$n[1].Boolean,"fg":"IsHit","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsHit"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"chipMaterial","t":4,"rt":$n[2].Material,"sn":"chipMaterial"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fallClip","t":4,"rt":$n[2].AudioClip,"sn":"fallClip"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fallRoot","t":4,"rt":$n[2].Transform,"sn":"fallRoot"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fallTime","t":4,"rt":$n[1].Single,"sn":"fallTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"hit","t":4,"rt":$n[1].Boolean,"sn":"hit","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*CFZATarget end.*/

    /*CFZAViewModel start.*/
    $m("CFZAViewModel", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":2,"n":"Fire","t":8,"sn":"Fire","rt":$n[1].Void},{"a":2,"n":"Fire","t":8,"pi":[{"n":"target","pt":$n[2].Vector3,"ps":0}],"sn":"Fire$1","rt":$n[1].Void,"p":[$n[2].Vector3]},{"a":1,"n":"Fire","t":8,"pi":[{"n":"target","pt":$n[2].Vector3,"ps":0},{"n":"withTracer","pt":$n[1].Boolean,"ps":1}],"sn":"Fire$2","rt":$n[1].Void,"p":[$n[2].Vector3,$n[1].Boolean]},{"a":2,"n":"SetAds","t":8,"pi":[{"n":"value","pt":$n[1].Boolean,"ps":0}],"sn":"SetAds","rt":$n[1].Void,"p":[$n[1].Boolean]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":1,"n":"ads","t":4,"rt":$n[1].Boolean,"sn":"ads","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"adsEuler","t":4,"rt":$n[2].Vector3,"sn":"adsEuler"},{"a":2,"n":"adsPosition","t":4,"rt":$n[2].Vector3,"sn":"adsPosition"},{"a":1,"n":"adsT","t":4,"rt":$n[1].Single,"sn":"adsT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"automatic","t":4,"rt":$n[1].Boolean,"sn":"automatic","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"baseFov","t":4,"rt":$n[1].Single,"sn":"baseFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"cam","t":4,"rt":$n[2].Camera,"sn":"cam"},{"a":1,"n":"clock","t":4,"rt":$n[1].Single,"sn":"clock","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"fireInterval","t":4,"rt":$n[1].Single,"sn":"fireInterval","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"flashScale","t":4,"rt":$n[2].Vector3,"sn":"flashScale"},{"a":1,"n":"flashTimer","t":4,"rt":$n[1].Single,"sn":"flashTimer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"hipEuler","t":4,"rt":$n[2].Vector3,"sn":"hipEuler"},{"a":2,"n":"hipPosition","t":4,"rt":$n[2].Vector3,"sn":"hipPosition"},{"a":1,"n":"kick","t":4,"rt":$n[1].Single,"sn":"kick","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HideInInspector()],"a":2,"n":"layoutOffset","t":4,"rt":$n[2].Vector3,"sn":"layoutOffset"},{"a":2,"n":"muzzleFlash","t":4,"rt":$n[2].GameObject,"sn":"muzzleFlash"},{"a":1,"n":"nextTracer","t":4,"rt":$n[1].Int32,"sn":"nextTracer","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"recoilOffset","t":4,"rt":$n[2].Vector3,"sn":"recoilOffset"},{"a":2,"n":"recoilPitch","t":4,"rt":$n[1].Single,"sn":"recoilPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"shake","t":4,"rt":$n[1].Single,"sn":"shake","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"spin","t":4,"rt":$n[1].Single,"sn":"spin","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"spinSpeed","t":4,"rt":$n[1].Single,"sn":"spinSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"spinner","t":4,"rt":$n[2].Transform,"sn":"spinner"},{"a":1,"n":"tracerLife","t":4,"rt":$n[1].Array.type(System.Single),"sn":"tracerLife"},{"a":2,"n":"tracerMaterial","t":4,"rt":$n[2].Material,"sn":"tracerMaterial"},{"a":2,"n":"tracerWidth","t":4,"rt":$n[1].Single,"sn":"tracerWidth","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"tracers","t":4,"rt":System.Array.type(UnityEngine.Transform),"sn":"tracers"}]}; }, $n);
    /*CFZAViewModel end.*/

    /*LunaController start.*/
    $m("LunaController", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":2,"n":"GameEnded","is":true,"t":8,"sn":"GameEnded","rt":$n[1].Void},{"a":2,"n":"GameStarted","is":true,"t":8,"sn":"GameStarted","rt":$n[1].Void},{"a":2,"n":"InstallFullGame","is":true,"t":8,"sn":"InstallFullGame","rt":$n[1].Void},{"a":2,"n":"Instance","is":true,"t":16,"rt":LunaController,"g":{"a":2,"n":"get_Instance","t":8,"rt":LunaController,"fg":"Instance","is":true},"s":{"a":1,"n":"set_Instance","t":8,"p":[LunaController],"rt":$n[1].Void,"fs":"Instance","is":true},"fn":"Instance"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Background music (BGM)", 0, null)],"a":2,"n":"backgroundMusic","t":4,"rt":$n[2].AudioClip,"sn":"backgroundMusic"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Card 1 video - Minigun (mp4, 16:9)", 0, null)],"a":2,"n":"card1Video","t":4,"rt":$n[4].VideoClip,"sn":"card1Video"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Card 2 video - Desert Eagle (mp4, 16:9)", 0, null)],"a":2,"n":"card2Video","t":4,"rt":$n[4].VideoClip,"sn":"card2Video"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("CTA after (0 = choose gun, 1 = target 1, 2 = target 2, 3 = target 3)", -1, null, false, null)],"a":2,"n":"ctaAfter","t":4,"rt":$n[1].Int32,"sn":"ctaAfter","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("CTA on card click (checked = tap a card -> end + store)", -1, null, false, null)],"a":2,"n":"ctaOnCardClick","t":4,"rt":$n[1].Boolean,"sn":"ctaOnCardClick","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"ended","is":true,"t":4,"rt":$n[1].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"started","is":true,"t":4,"rt":$n[1].Boolean,"sn":"started","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Time end (seconds, 0 = off) - show CTA after this time", -1, null, false, null)],"a":2,"n":"timeEnd","t":4,"rt":$n[1].Single,"sn":"timeEnd","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"backing":true,"n":"<Instance>k__BackingField","is":true,"t":4,"rt":LunaController,"sn":"Instance"}]}; }, $n);
    /*LunaController end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*CFZA.Playable.TextOutlineCopies start.*/
    $m("CFZA.Playable.TextOutlineCopies", function () { return {"att":1048577,"a":2,"at":[new UnityEngine.RequireComponent.ctor(UnityEngine.UI.Text)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"Build","t":8,"sn":"Build","rt":$n[1].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[1].Void},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[1].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[1].Void},{"a":1,"n":"SetCopiesActive","t":8,"pi":[{"n":"a","pt":$n[1].Boolean,"ps":0}],"sn":"SetCopiesActive","rt":$n[1].Void,"p":[$n[1].Boolean]},{"a":1,"n":"Sync","t":8,"pi":[{"n":"force","pt":$n[1].Boolean,"ps":0}],"sn":"Sync","rt":$n[1].Void,"p":[$n[1].Boolean]},{"a":1,"n":"baseColors","t":4,"rt":System.Array.type(UnityEngine.Color),"sn":"baseColors"},{"a":1,"n":"copies","t":4,"rt":System.Array.type(UnityEngine.UI.Text),"sn":"copies"},{"a":1,"n":"lastText","t":4,"rt":$n[1].String,"sn":"lastText"},{"a":1,"n":"offsets","t":4,"rt":System.Array.type(UnityEngine.Vector2),"sn":"offsets"},{"a":2,"n":"outlineColor","t":4,"rt":$n[2].Color,"sn":"outlineColor"},{"a":2,"n":"outlineSize","t":4,"rt":$n[1].Single,"sn":"outlineSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"shadow","t":4,"rt":$n[1].Boolean,"sn":"shadow","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"shadowColor","t":4,"rt":$n[2].Color,"sn":"shadowColor"},{"a":2,"n":"shadowOffset","t":4,"rt":$n[2].Vector2,"sn":"shadowOffset"},{"a":1,"n":"src","t":4,"rt":$n[3].Text,"sn":"src"}]}; }, $n);
    /*CFZA.Playable.TextOutlineCopies end.*/

    }});
