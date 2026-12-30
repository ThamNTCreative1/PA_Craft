/**
 * @version 1.0.9799.30281
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*MissingBlock.AdaptiveLayout start.*/
    /** @namespace MissingBlock */

    /**
     * @public
     * @class MissingBlock.AdaptiveLayout
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.AdaptiveLayout", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            cam: null,
            portraitFov: 0,
            landscapeFov: 0,
            portraitReference: null,
            landscapeReference: null,
            IsLandscape: false,
            scaler: null,
            lastW: 0,
            lastH: 0
        },
        ctors: {
            init: function () {
                this.portraitReference = new UnityEngine.Vector2();
                this.landscapeReference = new UnityEngine.Vector2();
                this.portraitFov = 70.0;
                this.landscapeFov = 55.0;
                this.portraitReference = new pc.Vec2( 1080, 1920 );
                this.landscapeReference = new pc.Vec2( 1920, 1080 );
            }
        },
        methods: {
            /*MissingBlock.AdaptiveLayout.OnEnable start.*/
            OnEnable: function () {
                this.scaler = this.GetComponent(UnityEngine.UI.CanvasScaler);
                this.lastW = (this.lastH = 0);
                this.Apply();
            },
            /*MissingBlock.AdaptiveLayout.OnEnable end.*/

            /*MissingBlock.AdaptiveLayout.Update start.*/
            Update: function () {
                if (UnityEngine.Screen.width !== this.lastW || UnityEngine.Screen.height !== this.lastH) {
                    this.Apply();
                }
            },
            /*MissingBlock.AdaptiveLayout.Update end.*/

            /*MissingBlock.AdaptiveLayout.Apply start.*/
            Apply: function () {
                this.lastW = UnityEngine.Screen.width;
                this.lastH = UnityEngine.Screen.height;
                if (!UnityEngine.Object.op_Implicit(this.scaler)) {
                    this.scaler = this.GetComponent(UnityEngine.UI.CanvasScaler);
                }
                this.IsLandscape = UnityEngine.Screen.width > UnityEngine.Screen.height;
                this.scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                this.scaler.referenceResolution = this.IsLandscape ? this.landscapeReference.$clone() : this.portraitReference.$clone();
                this.scaler.matchWidthOrHeight = this.IsLandscape ? 1.0 : 0.0;
                if (!UnityEngine.Object.op_Implicit(this.cam)) {
                    this.cam = UnityEngine.Camera.main;
                }
                if (UnityEngine.Object.op_Implicit(this.cam)) {
                    this.cam.fieldOfView = this.IsLandscape ? this.landscapeFov : this.portraitFov;
                }
            },
            /*MissingBlock.AdaptiveLayout.Apply end.*/


        }
    });
    /*MissingBlock.AdaptiveLayout end.*/

    /*MissingBlock.Chest start.*/
    /**
     * @public
     * @class MissingBlock.Chest
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.Chest", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            lidPivot: null,
            openAngle: 0,
            openDuration: 0,
            closeDuration: 0,
            emptyDecor: null,
            IsOpen: false,
            WasOpened: false,
            anim: null
        },
        props: {
            /**
             * @instance
             * @public
             * @readonly
             * @memberof MissingBlock.Chest
             * @function InteractPoint
             * @type UnityEngine.Vector3
             */
            InteractPoint: {
                get: function () {
                    return this.transform.position.$clone().add( this.transform.forward.$clone().clone().scale( -1.2 ) );
                }
            }
        },
        ctors: {
            init: function () {
                this.openAngle = -90.0;
                this.openDuration = 0.35;
                this.closeDuration = 0.25;
            }
        },
        methods: {
            /*MissingBlock.Chest.Reset start.*/
            Reset: function () {
                this.lidPivot = this.transform.Find("Model/LidPivot");
            },
            /*MissingBlock.Chest.Reset end.*/

            /*MissingBlock.Chest.ShowEmpty start.*/
            ShowEmpty: function () {
                if (UnityEngine.GameObject.op_Inequality(this.emptyDecor, null)) {
                    this.emptyDecor.SetActive(true);
                }
            },
            /*MissingBlock.Chest.ShowEmpty end.*/

            /*MissingBlock.Chest.Open start.*/
            Open: function (onOpened) {
                if (onOpened === void 0) { onOpened = null; }
                if (this.IsOpen) {
                    return;
                }
                this.IsOpen = true;
                this.WasOpened = true;
                if (this.anim != null) {
                    this.StopCoroutine$2(this.anim);
                }
                this.anim = this.StartCoroutine$1(this.Swing(this.openAngle, this.openDuration, MissingBlock.Tween.EaseOutBack, onOpened));
            },
            /*MissingBlock.Chest.Open end.*/

            /*MissingBlock.Chest.Close start.*/
            Close: function (onClosed) {
                if (onClosed === void 0) { onClosed = null; }
                if (!this.IsOpen) {
                    return;
                }
                if (UnityEngine.GameObject.op_Inequality(this.emptyDecor, null)) {
                    this.emptyDecor.SetActive(false);
                } // webs only while the chest is open
                this.IsOpen = false;
                if (this.anim != null) {
                    this.StopCoroutine$2(this.anim);
                }
                this.anim = this.StartCoroutine$1(this.Swing(0.0, this.closeDuration, MissingBlock.Tween.EaseInCubic, onClosed));
            },
            /*MissingBlock.Chest.Close end.*/

            /*MissingBlock.Chest.Swing start.*/
            Swing: function (target, duration, ease, done) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    from,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    from = this.lidPivot.localEulerAngles.x;
                                        if (from > 180.0) {
                                            from -= 360.0;
                                        }
                                        $enumerator.current = MissingBlock.Tween.Run(duration, Bridge.fn.bind(this, function (k) {
                                            this.lidPivot.localRotation = new pc.Quat().setFromEulerAngles_Unity( UnityEngine.Mathf.LerpUnclamped(from, target, k), 0, 0 );
                                        }), ease);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    !Bridge.staticEquals(done, null) ? done() : null;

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
            /*MissingBlock.Chest.Swing end.*/


        }
    });
    /*MissingBlock.Chest end.*/

    /*MissingBlock.GameFlow start.*/
    /**
     * @public
     * @class MissingBlock.GameFlow
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.GameFlow", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            assets: null,
            player: null,
            chests: null,
            timeLimit: 0,
            luna: null,
            chestsToOpen: 0,
            topText: null,
            celebrateDelay: 0,
            emptyOpenTime: 0,
            tutorialTapDistance: 0,
            fx: null,
            sfx: null,
            canvas: null,
            hotbar: null,
            tutorial: null,
            joystick: null,
            input: null,
            endOverlay: null,
            endButton: null,
            opened: 0,
            elapsed: 0,
            ended: false,
            busy: false,
            ctaSent: false,
            treasureFound: false,
            waitingCollect: false,
            lookedAround: false,
            walked: false
        },
        ctors: {
            init: function () {
                this.timeLimit = 20.0;
                this.chestsToOpen = 3;
                this.topText = "POV: you're missing one block";
                this.celebrateDelay = 0.9;
                this.emptyOpenTime = 0.8;
                this.tutorialTapDistance = 4.5;
            }
        },
        methods: {
            /*MissingBlock.GameFlow.Awake start.*/
            Awake: function () {
                if (UnityEngine.Component.op_Equality(this.canvas, null)) {
                    this.BuildUI();
                } // fallback: UI not baked into the scene yet
                if (UnityEngine.MonoBehaviour.op_Equality(UnityEngine.EventSystems.EventSystem.current, null) && UnityEngine.MonoBehaviour.op_Equality(UnityEngine.Object.FindObjectOfType(UnityEngine.EventSystems.EventSystem), null)) {
                    new UnityEngine.GameObject.$ctor4("EventSystem", [UnityEngine.EventSystems.EventSystem, UnityEngine.EventSystems.StandaloneInputModule]);
                }
                this.endOverlay.gameObject.SetActive(false);
                this.endButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.SendCTA));
                this.input.joystick = this.joystick;
                if (UnityEngine.MonoBehaviour.op_Equality(this.fx, null)) {
                    this.fx = UnityEngine.Object.FindObjectOfType(MissingBlock.MBTreasureFX);
                }
                this.player.joystick = this.joystick;
                this.player.input = this.input;
                this.player.addOnChestTapped(Bridge.fn.cacheBind(this, this.OnChestTapped));
            },
            /*MissingBlock.GameFlow.Awake end.*/

            /*MissingBlock.GameFlow.Start start.*/
            Start: function () {
                if (UnityEngine.Object.op_Implicit(this.luna)) {
                    this.timeLimit = this.luna.timeLimit;
                }
                var bgm = UnityEngine.Object.op_Implicit(this.luna) ? this.luna.bgm : this.assets.music;
                var musicOn = UnityEngine.Object.op_Implicit(this.luna) ? this.luna.musicEnabled : true;
                if (UnityEngine.Object.op_Implicit(bgm) && musicOn) {
                    var m = this.gameObject.AddComponent(UnityEngine.AudioSource);
                    m.clip = bgm;
                    m.loop = true;
                    m.playOnAwake = false;
                    m.volume = UnityEngine.Object.op_Implicit(this.luna) ? this.luna.musicVolume : 0.5;
                    m.Play();
                }
                this.input.addOnFirstLook(Bridge.fn.bind(this, function () {
                    this.lookedAround = true;
                }));
                this.UpdateTutorialPhase();
                this.input.addOnTap(Bridge.fn.cacheBind(this, this.OnScreenTap));
                Luna.Unity.LifeCycle.GameStarted();
            },
            /*MissingBlock.GameFlow.Start end.*/

            /*MissingBlock.GameFlow.BuildUI start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            BuildUI: function () {
                if (UnityEngine.Component.op_Inequality(this.canvas, null)) {
                    UnityEngine.Object.DestroyImmediate(this.canvas.gameObject);
                }
                if (UnityEngine.MonoBehaviour.op_Equality(UnityEngine.Object.FindObjectOfType(UnityEngine.EventSystems.EventSystem), null)) {
                    new UnityEngine.GameObject.$ctor4("EventSystem", [UnityEngine.EventSystems.EventSystem, UnityEngine.EventSystems.StandaloneInputModule]);
                }

                var cgo = new UnityEngine.GameObject.$ctor4("Canvas", [UnityEngine.Canvas, UnityEngine.UI.CanvasScaler, UnityEngine.UI.GraphicRaycaster]);
                this.canvas = cgo.GetComponent(UnityEngine.Canvas);
                this.canvas.renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay;
                var scaler = cgo.GetComponent(UnityEngine.UI.CanvasScaler);
                scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new pc.Vec2( 1080, 1920 );
                scaler.matchWidthOrHeight = 0.0;
                var layout = cgo.AddComponent(MissingBlock.AdaptiveLayout);
                layout.cam = this.player.cam;
                var root = this.canvas.transform;

                // joystick (bottom-left). Touches are read by MBInput, not by the EventSystem.
                var joyImg = MissingBlock.UIKit.Image("Joystick", root, this.assets.joystickFrame, new pc.Vec2( 300, 300 ), new pc.Vec2( 240, 470 ), new pc.Vec2( 0, 0 ), new pc.Vec2( 0.5, 0.5 ));
                var knob = MissingBlock.UIKit.Image("Knob", joyImg.transform, this.assets.joystickHandle, new pc.Vec2( 130, 130 ), pc.Vec2.ZERO.clone());
                this.joystick = joyImg.gameObject.AddComponent(MissingBlock.MBJoystick);
                this.joystick.knob = knob.rectTransform;
                this.input = cgo.AddComponent(MissingBlock.MBInput);
                this.input.joystick = this.joystick;

                // top text
                MissingBlock.UIKit.ShadowText("TopText", root, this.topText, this.assets.font, 42, new pc.Color( 1, 1, 1, 1 ), new pc.Vec2( 1040, 200 ), new pc.Vec2( 0, -150 ), UnityEngine.TextAnchor.MiddleCenter, new pc.Vec2( 0.5, 1 ), new pc.Vec2( 0.5, 1 ));

                this.hotbar = cgo.AddComponent(MissingBlock.Hotbar);
                this.hotbar.assets = this.assets;
                this.hotbar.Build(root);
                this.tutorial = cgo.AddComponent(MissingBlock.TutorialGuide);
                this.tutorial.assets = this.assets;
                this.tutorial.cam = this.player.cam;
                this.tutorial.joystick = this.joystick;
                this.tutorial.Build(root);

                // crosshair in the middle of the screen
                var ch = MissingBlock.UIKit.Image("Crosshair", root, this.assets.crosshair, new pc.Vec2( 64, 64 ), pc.Vec2.ZERO.clone());
                ch.transform.SetSiblingIndex(2);

                // CTA: invisible full-screen button shown when time is up or the block was collected
                this.endOverlay = MissingBlock.UIKit.Stretch("CtaButton", root);
                var eo = this.endOverlay.gameObject.AddComponent(UnityEngine.UI.Image);
                eo.color = new pc.Color( 0, 0, 0, 0.0 );
                eo.raycastTarget = true;
                this.endButton = this.endOverlay.gameObject.AddComponent(UnityEngine.UI.Button);
                this.endButton.transition = UnityEngine.UI.Selectable.Transition.None;
                this.endOverlay.gameObject.SetActive(false);
            },
            /*MissingBlock.GameFlow.BuildUI end.*/

            /*MissingBlock.GameFlow.Update start.*/
            Update: function () {
                if (this.ended) {
                    return;
                }
                this.elapsed += UnityEngine.Time.deltaTime;
                if (this.elapsed >= this.timeLimit && !this.treasureFound) {
                    this.EndGame();
                }
            },
            /*MissingBlock.GameFlow.Update end.*/

            /*MissingBlock.GameFlow.NearestUnopened start.*/
            NearestUnopened: function () {
                var $t;
                var best = null;
                var bd = 3.40282347E+38;
                $t = Bridge.getEnumerator(this.chests);
                try {
                    while ($t.moveNext()) {
                        var c = $t.Current;
                        if (c.WasOpened) {
                            continue;
                        }
                        var d = pc.Vec3.distance( this.player.transform.position, c.transform.position );
                        if (d < bd) {
                            bd = d;
                            best = c;
                        }
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                return best;
            },
            /*MissingBlock.GameFlow.NearestUnopened end.*/

            /*MissingBlock.GameFlow.UpdateTutorialPhase start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            UpdateTutorialPhase: function () {
                if (this.opened > 0 || this.ended) {
                    this.tutorial.SetMoveHint(false);
                    if (this.tutorial.Current !== MissingBlock.TutorialGuide.Phase.Collect) {
                        this.tutorial.Set(MissingBlock.TutorialGuide.Phase.None);
                    }
                    return;
                }
                var aimed = this.player.ChestUnderCrosshair();
                var next = UnityEngine.MonoBehaviour.op_Inequality(aimed, null) ? aimed : this.NearestUnopened();
                this.tutorial.TargetChest = UnityEngine.MonoBehaviour.op_Inequality(next, null) ? next.transform : null;

                var want = new MissingBlock.TutorialGuide.Phase();
                if (UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null) && this.joystick.IsHeld && this.joystick.Direction.lengthSq() > 0.04) {
                    this.walked = true;
                }
                if (!this.lookedAround) {
                    want = MissingBlock.TutorialGuide.Phase.Look;
                } else {
                    if (UnityEngine.MonoBehaviour.op_Inequality(aimed, null)) {
                        want = MissingBlock.TutorialGuide.Phase.Tap;
                    } else {
                        if (!this.walked) {
                            want = MissingBlock.TutorialGuide.Phase.Move;
                        } else {
                            want = MissingBlock.TutorialGuide.Phase.None;
                        }
                    }
                }
                if (this.tutorial.Current !== want) {
                    this.tutorial.Set(want);
                }
                this.tutorial.SetMoveHint(this.lookedAround && !this.walked);
            },
            /*MissingBlock.GameFlow.UpdateTutorialPhase end.*/

            /*MissingBlock.GameFlow.LateUpdate start.*/
            LateUpdate: function () {
                if (this.ended || this.busy || this.opened > 0) {
                    return;
                }
                this.UpdateTutorialPhase();
            },
            /*MissingBlock.GameFlow.LateUpdate end.*/

            /*MissingBlock.GameFlow.CloseForTutorial start.*/
            CloseForTutorial: function (c) {
                return pc.Vec3.distance( this.player.transform.position, c.transform.position ) <= this.tutorialTapDistance;
            },
            /*MissingBlock.GameFlow.CloseForTutorial end.*/

            /*MissingBlock.GameFlow.OnChestTapped start.*/
            OnChestTapped: function (chest) {
                if (this.ended || this.busy || chest.WasOpened) {
                    return;
                }
                if (!this.player.InRange(chest)) {
                    if (this.opened === 0) {
                        this.tutorial.TargetChest = chest.transform;
                        this.tutorial.Set(MissingBlock.TutorialGuide.Phase.Move);
                    }
                    this.StartCoroutine$1(MissingBlock.Tween.Punch(chest.transform, 0.08, 0.25));
                    return;
                }
                this.tutorial.Set(MissingBlock.TutorialGuide.Phase.None);
                this.tutorial.SetMoveHint(false);
                this.Play(this.assets.chestOpen);
                this.opened = (this.opened + 1) | 0;
                var hasBlock = this.opened >= this.chestsToOpen;
                var top = chest.transform.position.$clone().add( pc.Vec3.UP.clone().clone().scale( 0.6 ) );
                if (!hasBlock) {
                    // empty chest: no input lock and no camera snap, the player keeps looking/walking freely
                    chest.Open(Bridge.fn.bind(this, function () {
                        chest.ShowEmpty();
                        this.fx.PlayEmpty(top);
                    }));
                    return;
                }
                this.treasureFound = true;
                this.busy = true;
                this.player.ControlEnabled = false;
                this.input.Blocked = true;
                this.input.ReleaseAll();
                this.player.LookAt(chest.transform.position.$clone().add( pc.Vec3.UP.clone().clone().scale( 0.4 ) ));
                chest.Open(Bridge.fn.bind(this, function () {
                    this.fx.PlayTreasure(top, Bridge.fn.cacheBind(this, this.WaitForCollect));
                }));
            },
            /*MissingBlock.GameFlow.OnChestTapped end.*/

            /*MissingBlock.GameFlow.WaitForCollect start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            WaitForCollect: function () {
                if (this.ended) {
                    return;
                }
                this.waitingCollect = true;
                this.input.Blocked = false;
                this.input.IgnoreFor(0.1);
                this.tutorial.TargetChest = this.fx.diamond;
                this.tutorial.Set(MissingBlock.TutorialGuide.Phase.Collect);
            },
            /*MissingBlock.GameFlow.WaitForCollect end.*/

            /*MissingBlock.GameFlow.OnScreenTap start.*/
            OnScreenTap: function (screen) {
                if (!this.waitingCollect || this.ended) {
                    return;
                }
                this.waitingCollect = false;
                this.input.Blocked = true;
                this.tutorial.Set(MissingBlock.TutorialGuide.Phase.None);
                this.StartCoroutine$1(this.CollectDiamond());
            },
            /*MissingBlock.GameFlow.OnScreenTap end.*/

            /*MissingBlock.GameFlow.CollectDiamond start.*/
            CollectDiamond: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    slot,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    slot = UnityEngine.RectTransformUtility.WorldToScreenPoint(null, this.hotbar.EmptySlotRect.position);
                                        $enumerator.current = this.StartCoroutine$1(this.fx.FlyDiamondTo(slot, 0.55));
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.hotbar.FillEmptySlot(this.assets.missingBlockIcon);
                                        this.Play(this.assets.pop);
                                        this.player.SwingArm();
                                        this.StartCoroutine$1(this.hotbar.PulseEmptySlot(this.celebrateDelay));
                                        $enumerator.current = new UnityEngine.WaitForSeconds(this.celebrateDelay);
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    this.EndGame();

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
            /*MissingBlock.GameFlow.CollectDiamond end.*/

            /*MissingBlock.GameFlow.EndGame start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            EndGame: function () {
                if (this.ended) {
                    return;
                }
                this.ended = true;
                this.player.ControlEnabled = false;
                this.input.Blocked = true;
                this.input.ReleaseAll();
                this.tutorial.Set(MissingBlock.TutorialGuide.Phase.None);
                this.tutorial.SetMoveHint(false);
                this.endOverlay.gameObject.SetActive(true);
                this.endOverlay.SetAsLastSibling();
            },
            /*MissingBlock.GameFlow.EndGame end.*/

            /*MissingBlock.GameFlow.SendCTA start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            SendCTA: function () {
                if (this.ctaSent) {
                    return;
                }
                this.ctaSent = true;
                Luna.Unity.LifeCycle.GameEnded();
                Luna.Unity.Playable.InstallFullGame();
            },
            /*MissingBlock.GameFlow.SendCTA end.*/

            /*MissingBlock.GameFlow.DebugOpenNext start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.GameFlow
             * @memberof MissingBlock.GameFlow
             * @return  {void}
             */
            DebugOpenNext: function () {
                var c = this.NearestUnopened();
                if (UnityEngine.MonoBehaviour.op_Equality(c, null)) {
                    return;
                }
                this.player.transform.position = c.transform.position.$clone().add( new pc.Vec3( 0, 0, -1 ).clone().scale( 3.0 ) );
                this.OnChestTapped(c);
            },
            /*MissingBlock.GameFlow.DebugOpenNext end.*/

            /*MissingBlock.GameFlow.Play start.*/
            Play: function (clip) {
                if (!UnityEngine.Object.op_Implicit(clip)) {
                    return;
                }
                if (!UnityEngine.Object.op_Implicit(this.sfx)) {
                    this.sfx = this.gameObject.AddComponent(UnityEngine.AudioSource);
                    this.sfx.playOnAwake = false;
                }
                this.sfx.PlayOneShot$1(clip, UnityEngine.Object.op_Implicit(this.luna) ? this.luna.sfxVolume : 1.0);
            },
            /*MissingBlock.GameFlow.Play end.*/


        }
    });
    /*MissingBlock.GameFlow end.*/

    /*MissingBlock.Hotbar start.*/
    /**
     * @public
     * @class MissingBlock.Hotbar
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.Hotbar", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            assets: null,
            emptySlot: 0,
            bottomMargin: 0,
            root: null,
            slots: null,
            icons: null,
            selector: null,
            statusRoot: null,
            xpFill: null,
            levelText: null,
            hearts: 0,
            food: 0,
            armorPoints: 0,
            xp: 0,
            level: 0
        },
        props: {
            EmptySlotRect: {
                get: function () {
                    return this.slots[this.emptySlot];
                }
            }
        },
        ctors: {
            init: function () {
                this.emptySlot = 4;
                this.bottomMargin = 40.0;
                this.slots = System.Array.init(9, null, UnityEngine.RectTransform);
                this.icons = System.Array.init(9, null, UnityEngine.UI.Image);
                this.hearts = 10;
                this.food = 10;
                this.armorPoints = 8;
                this.xp = 0.6;
                this.level = 23;
            }
        },
        methods: {
            /*MissingBlock.Hotbar.Build start.*/
            Build: function (canvas) {
                var $t;
                var W = MissingBlock.UIKit.Px(182), H = MissingBlock.UIKit.Px(22);
                var bg = MissingBlock.UIKit.Image("Hotbar", canvas, this.assets.hotbar, new pc.Vec2( W, H ), new pc.Vec2( 0, this.bottomMargin ), new pc.Vec2( 0.5, 0 ), new pc.Vec2( 0.5, 0 ));
                this.root = bg.rectTransform;
                this.slots = System.Array.init(9, null, UnityEngine.RectTransform);
                this.icons = System.Array.init(9, null, UnityEngine.UI.Image);
                var f = 0;
                for (var i = 0; i < 9; i = (i + 1) | 0) {
                    var x = -W / 2 + MissingBlock.UIKit.Px(((((1 + Bridge.Int.mul(i, 20)) | 0) + 10) | 0));
                    this.slots[i] = MissingBlock.UIKit.Rect("Slot" + i, this.root, new pc.Vec2( MissingBlock.UIKit.Px(16), MissingBlock.UIKit.Px(16) ), new pc.Vec2( x, 0 ));
                    var img = MissingBlock.UIKit.Image("Icon", this.slots[i], null, new pc.Vec2( MissingBlock.UIKit.Px(16), MissingBlock.UIKit.Px(16) ), pc.Vec2.ZERO.clone());
                    this.icons[i] = img;
                    if (i === this.emptySlot || this.assets.hotbarItems == null || this.assets.hotbarItems.length === 0) {
                        img.enabled = false;
                        continue;
                    }
                    img.sprite = ($t = this.assets.hotbarItems)[f % this.assets.hotbarItems.length];
                    f = (f + 1) | 0;
                }
                this.selector = MissingBlock.UIKit.Image("Selector", this.root, this.assets.selector, new pc.Vec2( MissingBlock.UIKit.Px(24), MissingBlock.UIKit.Px(24) ), new pc.Vec2( this.slots[this.emptySlot].anchoredPosition.x, 0 ));
                this.BuildStatus();
            },
            /*MissingBlock.Hotbar.Build end.*/

            /*MissingBlock.Hotbar.BuildStatus start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.Hotbar
             * @memberof MissingBlock.Hotbar
             * @return  {void}
             */
            BuildStatus: function () {
                if (UnityEngine.Object.op_Implicit(this.statusRoot)) {
                    UnityEngine.Object.DestroyImmediate(this.statusRoot.gameObject);
                }
                var W = MissingBlock.UIKit.Px(182);
                this.statusRoot = MissingBlock.UIKit.Rect("Status", this.root, new pc.Vec2( W, MissingBlock.UIKit.Px(30) ), pc.Vec2.ZERO.clone(), new pc.Vec2( 0.5, 1 ), new pc.Vec2( 0.5, 0 ));
                var icon = new pc.Vec2( MissingBlock.UIKit.Px(9), MissingBlock.UIKit.Px(9) );
                var TL = new pc.Vec2( 0, 0 ), TR = new pc.Vec2( 1, 0 );

                // XP bar
                var bg = MissingBlock.UIKit.Image("XpBar", this.statusRoot, this.assets.xpBackground, new pc.Vec2( W, MissingBlock.UIKit.Px(5) ), new pc.Vec2( 0, MissingBlock.UIKit.Px(1) ), TL.$clone(), TL.$clone());
                bg.preserveAspect = false;
                this.xpFill = MissingBlock.UIKit.Image("Fill", bg.transform, this.assets.xpFill, new pc.Vec2( MissingBlock.UIKit.Px(180), MissingBlock.UIKit.Px(3) ), new pc.Vec2( MissingBlock.UIKit.Px(1), 0 ), new pc.Vec2( 0, 0.5 ), new pc.Vec2( 0, 0.5 ));
                this.xpFill.preserveAspect = false;
                this.xpFill.type = UnityEngine.UI.Image.Type.Filled;
                this.xpFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
                this.xpFill.fillAmount = this.xp;
                this.levelText = MissingBlock.UIKit.ShadowText("Level", this.statusRoot, Bridge.toString(this.level), this.assets.font, Bridge.Int.clip32(MissingBlock.UIKit.Px(9)), new pc.Color( 0.5, 1.0, 0.13, 1 ), new pc.Vec2( MissingBlock.UIKit.Px(40), MissingBlock.UIKit.Px(10) ), new pc.Vec2( 0, MissingBlock.UIKit.Px(3) ), UnityEngine.TextAnchor.MiddleCenter, new pc.Vec2( 0.5, 0 ), new pc.Vec2( 0.5, 0 ), 3.0);

                var row1 = MissingBlock.UIKit.Px(9), row2 = MissingBlock.UIKit.Px(19);
                var heartsRow = MissingBlock.UIKit.Rect("Hearts", this.statusRoot, new pc.Vec2( MissingBlock.UIKit.Px(81), icon.y ), new pc.Vec2( 0, row1 ), TL.$clone(), TL.$clone());
                for (var i = 0; i < 10; i = (i + 1) | 0) {
                    MissingBlock.UIKit.Image("Heart" + i, heartsRow, i < this.hearts ? this.assets.heart : this.assets.heartEmpty, icon, new pc.Vec2( MissingBlock.UIKit.Px(Bridge.Int.mul(i, 8)), 0 ), TL.$clone(), TL.$clone());
                }
                var foodRow = MissingBlock.UIKit.Rect("Food", this.statusRoot, new pc.Vec2( MissingBlock.UIKit.Px(81), icon.y ), new pc.Vec2( 0, row1 ), TR.$clone(), TR.$clone());
                for (var i1 = 0; i1 < 10; i1 = (i1 + 1) | 0) {
                    MissingBlock.UIKit.Image("Food" + i1, foodRow, i1 < this.food ? this.assets.food : this.assets.heartEmpty, icon, new pc.Vec2( -MissingBlock.UIKit.Px(Bridge.Int.mul(i1, 8)), 0 ), TR.$clone(), TR.$clone());
                }
                if (this.armorPoints > 0) {
                    var armorRow = MissingBlock.UIKit.Rect("Armor", this.statusRoot, new pc.Vec2( MissingBlock.UIKit.Px(81), icon.y ), new pc.Vec2( 0, row2 ), TL.$clone(), TL.$clone());
                    for (var i2 = 0; i2 < 10; i2 = (i2 + 1) | 0) {
                        MissingBlock.UIKit.Image("Armor" + i2, armorRow, i2 < this.armorPoints ? this.assets.armor : this.assets.armorEmpty, icon, new pc.Vec2( MissingBlock.UIKit.Px(Bridge.Int.mul(i2, 8)), 0 ), TL.$clone(), TL.$clone());
                    }
                }
            },
            /*MissingBlock.Hotbar.BuildStatus end.*/

            /*MissingBlock.Hotbar.FillEmptySlot start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.Hotbar
             * @memberof MissingBlock.Hotbar
             * @param   {UnityEngine.Sprite}    sprite
             * @return  {void}
             */
            FillEmptySlot: function (sprite) {
                var img = this.icons[this.emptySlot];
                img.sprite = sprite;
                img.enabled = true;
                this.StartCoroutine$1(MissingBlock.Tween.Punch(img.transform, 0.5, 0.4));
                this.StartCoroutine$1(MissingBlock.Tween.Punch(this.selector.transform, 0.3, 0.4));
            },
            /*MissingBlock.Hotbar.FillEmptySlot end.*/

            /*MissingBlock.Hotbar.PulseEmptySlot start.*/
            PulseEmptySlot: function (seconds) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    t,
                    b,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    t = 0;
                                        b = this.selector.transform.localScale.$clone();
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( t < seconds ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    t += UnityEngine.Time.deltaTime;
                                        this.selector.transform.localScale = b.$clone().clone().scale( (1.0 + 0.08 * Math.sin(t * 8.0)) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 4: {
                                    this.selector.transform.localScale = b.$clone();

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
            /*MissingBlock.Hotbar.PulseEmptySlot end.*/


        }
    });
    /*MissingBlock.Hotbar end.*/

    /*MissingBlock.LookArea start.*/
    /**
     * @public
     * @class MissingBlock.LookArea
     * @augments UnityEngine.MonoBehaviour
     * @implements  UnityEngine.EventSystems.IPointerDownHandler
     * @implements  UnityEngine.EventSystems.IInitializePotentialDragHandler
     * @implements  UnityEngine.EventSystems.IBeginDragHandler
     * @implements  UnityEngine.EventSystems.IDragHandler
     * @implements  UnityEngine.EventSystems.IEndDragHandler
     * @implements  UnityEngine.EventSystems.IPointerUpHandler
     */
    Bridge.define("MissingBlock.LookArea", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IInitializePotentialDragHandler,UnityEngine.EventSystems.IBeginDragHandler,UnityEngine.EventSystems.IDragHandler,UnityEngine.EventSystems.IEndDragHandler,UnityEngine.EventSystems.IPointerUpHandler],
        fields: {
            input: null
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnInitializePotentialDrag", "UnityEngine$EventSystems$IInitializePotentialDragHandler$OnInitializePotentialDrag",
            "OnBeginDrag", "UnityEngine$EventSystems$IBeginDragHandler$OnBeginDrag",
            "OnDrag", "UnityEngine$EventSystems$IDragHandler$OnDrag",
            "OnEndDrag", "UnityEngine$EventSystems$IEndDragHandler$OnEndDrag",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        methods: {
            /*MissingBlock.LookArea.OnPointerDown start.*/
            OnPointerDown: function (e) {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.LookDown(e.pointerId, e.position);
                }
            },
            /*MissingBlock.LookArea.OnPointerDown end.*/

            /*MissingBlock.LookArea.OnInitializePotentialDrag start.*/
            OnInitializePotentialDrag: function (e) {
                e.useDragThreshold = false;
            },
            /*MissingBlock.LookArea.OnInitializePotentialDrag end.*/

            /*MissingBlock.LookArea.OnBeginDrag start.*/
            OnBeginDrag: function (e) {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.LookDrag(e.pointerId, e.position);
                }
            },
            /*MissingBlock.LookArea.OnBeginDrag end.*/

            /*MissingBlock.LookArea.OnDrag start.*/
            OnDrag: function (e) {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.LookDrag(e.pointerId, e.position);
                }
            },
            /*MissingBlock.LookArea.OnDrag end.*/

            /*MissingBlock.LookArea.OnEndDrag start.*/
            OnEndDrag: function (e) {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.LookDrag(e.pointerId, e.position);
                }
            },
            /*MissingBlock.LookArea.OnEndDrag end.*/

            /*MissingBlock.LookArea.OnPointerUp start.*/
            OnPointerUp: function (e) {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.LookUp(e.pointerId, e.position);
                }
            },
            /*MissingBlock.LookArea.OnPointerUp end.*/


        }
    });
    /*MissingBlock.LookArea end.*/

    /*MissingBlock.LunaController start.*/
    /**
     * @public
     * @class MissingBlock.LunaController
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            timeLimit: 0,
            bgm: null,
            musicEnabled: false,
            musicVolume: 0,
            sfxVolume: 0
        },
        ctors: {
            init: function () {
                this.timeLimit = 20.0;
                this.musicEnabled = true;
                this.musicVolume = 0.5;
                this.sfxVolume = 1.0;
            }
        }
    });
    /*MissingBlock.LunaController end.*/

    /*MissingBlock.MBAssets start.*/
    /**
     * @public
     * @class MissingBlock.MBAssets
     * @augments UnityEngine.ScriptableObject
     */
    Bridge.define("MissingBlock.MBAssets", {
        inherits: [UnityEngine.ScriptableObject],
        statics: {
            fields: {
                /**
                 * @static
                 * @public
                 * @memberof MissingBlock.MBAssets
                 * @constant
                 * @default 4.0
                 * @type number
                 */
                PixelScale: 0
            },
            ctors: {
                init: function () {
                    this.PixelScale = 4.0;
                }
            }
        },
        fields: {
            panel: null,
            slot: null,
            hotbar: null,
            selector: null,
            hand: null,
            arrow: null,
            close: null,
            crosshair: null,
            heart: null,
            heartEmpty: null,
            food: null,
            armor: null,
            armorEmpty: null,
            xpBackground: null,
            xpFill: null,
            joystickFrame: null,
            joystickHandle: null,
            missingBlockIcon: null,
            hotbarItems: null,
            music: null,
            chestOpen: null,
            chestClose: null,
            pop: null,
            step: null,
            font: null
        }
    });
    /*MissingBlock.MBAssets end.*/
    /** @namespace System */

    /**
     * @memberof System
     * @callback System.Action
     * @return  {void}
     */


    /*MissingBlock.MBInput start.*/
    /**
     * @public
     * @class MissingBlock.MBInput
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.MBInput", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            props: {
                /**
                 * @static
                 * @public
                 * @readonly
                 * @memberof MissingBlock.MBInput
                 * @function PixelScale
                 * @type number
                 */
                PixelScale: {
                    get: function () {
                        return UnityEngine.Mathf.Max(1.0, UnityEngine.Mathf.Min(UnityEngine.Screen.width, UnityEngine.Screen.height)) / 1080.0;
                    }
                }
            },
            methods: {
                /*MissingBlock.MBInput.TouchAlive:static start.*/
                TouchAlive: function (id) {
                    for (var i = 0; i < UnityEngine.Input.touchCount; i = (i + 1) | 0) {
                        if (UnityEngine.Input.GetTouch(i).fingerId === id) {
                            return true;
                        }
                    }
                    return false;
                },
                /*MissingBlock.MBInput.TouchAlive:static end.*/


            }
        },
        fields: {
            joystick: null,
            tapMaxPixels: 0,
            tapMaxTime: 0,
            /**
             * @instance
             * @public
             * @memberof MissingBlock.MBInput
             * @type boolean
             */
            Blocked: false,
            lookedOnce: false,
            joyFinger: 0,
            lookFinger: 0,
            lookLast: null,
            lookStart: null,
            lookStartTime: 0,
            lookDelta: null,
            ignoreUntil: 0,
            mouseHeld: false,
            touchSeen: false,
            joyPending: false,
            lookNoTap: false
        },
        events: {
            OnTap: null,
            /**
             * @instance
             * @public
             * @this MissingBlock.MBInput
             * @memberof MissingBlock.MBInput
             * @function addOnFirstLook
             * @param   {System.Action}    value
             * @return  {void}
             */
            /**
             * @instance
             * @public
             * @this MissingBlock.MBInput
             * @memberof MissingBlock.MBInput
             * @function removeOnFirstLook
             * @param   {System.Action}    value
             * @return  {void}
             */
            OnFirstLook: null
        },
        props: {
            TapPx: {
                get: function () {
                    return this.tapMaxPixels * MissingBlock.MBInput.PixelScale;
                }
            },
            /**
             * @instance
             * @public
             * @readonly
             * @memberof MissingBlock.MBInput
             * @function IsLooking
             * @type boolean
             */
            IsLooking: {
                get: function () {
                    return this.lookFinger !== -999;
                }
            }
        },
        ctors: {
            init: function () {
                this.lookLast = new UnityEngine.Vector2();
                this.lookStart = new UnityEngine.Vector2();
                this.lookDelta = new UnityEngine.Vector2();
                this.tapMaxPixels = 70.0;
                this.tapMaxTime = 0.6;
                this.joyFinger = -999;
                this.lookFinger = -999;
            }
        },
        methods: {
            /*MissingBlock.MBInput.ConsumeLookDelta start.*/
            ConsumeLookDelta: function () {
                var d = this.lookDelta.$clone();
                this.lookDelta = pc.Vec2.ZERO.clone();
                return d.$clone();
            },
            /*MissingBlock.MBInput.ConsumeLookDelta end.*/

            /*MissingBlock.MBInput.IgnoreFor start.*/
            IgnoreFor: function (seconds) {
                this.ignoreUntil = UnityEngine.Time.realtimeSinceStartup + seconds;
            },
            /*MissingBlock.MBInput.IgnoreFor end.*/

            /*MissingBlock.MBInput.ReleaseAll start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.MBInput
             * @memberof MissingBlock.MBInput
             * @return  {void}
             */
            ReleaseAll: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                    this.joystick.Release();
                }
                if (this.joyFinger !== -999) {
                    this.joyPending = true;
                }
                this.lookNoTap = true;
                this.lookDelta = pc.Vec2.ZERO.clone();
            },
            /*MissingBlock.MBInput.ReleaseAll end.*/

            /*MissingBlock.MBInput.Update start.*/
            Update: function () {
                var count = UnityEngine.Input.touchCount;
                if (count > 0) {
                    if (!this.touchSeen) {
                        this.touchSeen = true;
                        // a slot taken by an emulated mouse press would block the real finger
                        if (this.joyFinger === -1) {
                            if (UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                                this.joystick.Release();
                            }
                            this.joyFinger = -999;
                        }
                        this.mouseHeld = false;
                    }
                    for (var i = 0; i < count; i = (i + 1) | 0) {
                        var t = UnityEngine.Input.GetTouch(i);
                        if (t.phase === UnityEngine.TouchPhase.Began) {
                            // a recycled id whose "Ended" we never got: drop the old slot first
                            if (t.fingerId === this.joyFinger) {
                                this.Drop(t.fingerId);
                            }
                            this.Down(t.fingerId, t.position);
                        } else if (t.phase === UnityEngine.TouchPhase.Ended || t.phase === UnityEngine.TouchPhase.Canceled) {
                            this.Up(t.fingerId, t.position);
                        } else {
                            this.Held(t.fingerId, t.position);
                        }
                    }
                }
                // free slots whose finger is gone without an Ended/Canceled event (happens in some browsers)
                if (this.joyFinger >= 0 && !MissingBlock.MBInput.TouchAlive(this.joyFinger)) {
                    this.Drop(this.joyFinger);
                }
                if (this.touchSeen) {
                    return;
                }

                // mouse: editor and desktop browsers
                var m = UnityEngine.Vector2.FromVector3(UnityEngine.Input.mousePosition.$clone());
                if (UnityEngine.Input.GetMouseButtonDown(0)) {
                    if (this.mouseHeld) {
                        this.Drop(-1);
                    }
                    this.mouseHeld = true;
                    this.Down(-1, m);
                } else if (this.mouseHeld && UnityEngine.Input.GetMouseButton(0)) {
                    this.Held(-1, m);
                }
                if (this.mouseHeld && !UnityEngine.Input.GetMouseButton(0)) {
                    this.mouseHeld = false;
                    this.Up(-1, m);
                }
            },
            /*MissingBlock.MBInput.Update end.*/

            /*MissingBlock.MBInput.Drop start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.MBInput
             * @memberof MissingBlock.MBInput
             * @param   {number}    id
             * @return  {void}
             */
            Drop: function (id) {
                if (id === this.joyFinger) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                        this.joystick.Release();
                    }
                    this.joyFinger = -999;
                    this.joyPending = false;
                }
            },
            /*MissingBlock.MBInput.Drop end.*/

            /*MissingBlock.MBInput.Down start.*/
            Down: function (id, p) {
                if (this.joyFinger !== -999 || UnityEngine.MonoBehaviour.op_Equality(this.joystick, null) || !this.joystick.IsInside(p)) {
                    return;
                } // everything else is the LookArea's job
                var held = this.Blocked || UnityEngine.Time.realtimeSinceStartup < this.ignoreUntil; // track the finger, apply it once unblocked
                this.joyFinger = id;
                this.joyPending = held;
                if (!held) {
                    this.joystick.Press(p);
                }
            },
            /*MissingBlock.MBInput.Down end.*/

            /*MissingBlock.MBInput.Held start.*/
            Held: function (id, p) {
                if (id !== this.joyFinger || this.Blocked) {
                    return;
                }
                if (this.joyPending) {
                    this.joyPending = false;
                    this.joystick.Press(p);
                } else {
                    this.joystick.Drag(p);
                }
            },
            /*MissingBlock.MBInput.Held end.*/

            /*MissingBlock.MBInput.Up start.*/
            Up: function (id, p) {
                if (id === this.joyFinger) {
                    this.joystick.Release();
                    this.joyFinger = -999;
                    this.joyPending = false;
                }
            },
            /*MissingBlock.MBInput.Up end.*/

            /*MissingBlock.MBInput.LookDown start.*/
            LookDown: function (id, p) {
                if (this.lookFinger !== -999) {
                    return;
                } // one look finger at a time
                if (UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null) && this.joystick.IsInside(p)) {
                    return;
                } // that finger belongs to the joystick
                var held = this.Blocked || UnityEngine.Time.realtimeSinceStartup < this.ignoreUntil;
                this.lookFinger = id;
                this.lookLast = (this.lookStart = p.$clone());
                this.lookStartTime = UnityEngine.Time.realtimeSinceStartup;
                this.lookNoTap = held;
            },
            /*MissingBlock.MBInput.LookDown end.*/

            /*MissingBlock.MBInput.LookDrag start.*/
            LookDrag: function (id, p) {
                if (id !== this.lookFinger) {
                    return;
                }
                if (!this.Blocked) {
                    this.lookDelta = this.lookDelta.$clone().add( p.$clone().sub( this.lookLast ) );
                }
                this.lookLast = p.$clone();
                if (!this.Blocked && !this.lookedOnce && (p.$clone().sub( this.lookStart )).length() > this.TapPx) {
                    this.lookedOnce = true;
                    if (!Bridge.staticEquals(this.OnFirstLook, null)) {
                        this.OnFirstLook();
                    }
                }
            },
            /*MissingBlock.MBInput.LookDrag end.*/

            /*MissingBlock.MBInput.LookUp start.*/
            LookUp: function (id, p) {
                if (id !== this.lookFinger) {
                    return;
                }
                this.lookFinger = -999;
                var isTap = !this.lookNoTap && !this.Blocked && (p.$clone().sub( this.lookStart )).length() <= this.TapPx && UnityEngine.Time.realtimeSinceStartup - this.lookStartTime <= this.tapMaxTime;
                this.lookNoTap = false;
                if (isTap && !Bridge.staticEquals(this.OnTap, null)) {
                    this.OnTap(p.$clone());
                }
            },
            /*MissingBlock.MBInput.LookUp end.*/


        }
    });
    /*MissingBlock.MBInput end.*/

    /*MissingBlock.MBJoystick start.*/
    /**
     * @public
     * @class MissingBlock.MBJoystick
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.MBJoystick", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            knob: null,
            knobRange: 0,
            touchArea: 0,
            Direction: null,
            IsHeld: false,
            bg: null
        },
        props: {
            Bg: {
                get: function () {
                    if (UnityEngine.Component.op_Equality(this.bg, null)) {
                        this.bg = Bridge.cast(this.transform, UnityEngine.RectTransform);
                    }
                    return this.bg;
                }
            },
            Radius: {
                get: function () {
                    return this.Bg.rect.width * 0.5;
                }
            }
        },
        ctors: {
            init: function () {
                this.Direction = new UnityEngine.Vector2();
                this.knobRange = 0.5;
                this.touchArea = 1.15;
            }
        },
        methods: {
            /*MissingBlock.MBJoystick.Local start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.MBJoystick
             * @memberof MissingBlock.MBJoystick
             * @param   {UnityEngine.Vector2}    screen
             * @return  {UnityEngine.Vector2}
             */
            Local: function (screen) {
                var local = { v : new UnityEngine.Vector2() };
                UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(this.Bg, screen, null, local);
                return local.v.$clone().sub( this.Bg.rect.center );
            },
            /*MissingBlock.MBJoystick.Local end.*/

            /*MissingBlock.MBJoystick.IsInside start.*/
            IsInside: function (screen) {
                if (!this.isActiveAndEnabled) {
                    return false;
                }
                return this.Local(screen).length() <= this.Radius * this.touchArea;
            },
            /*MissingBlock.MBJoystick.IsInside end.*/

            /*MissingBlock.MBJoystick.Press start.*/
            Press: function (screen) {
                this.IsHeld = true;
                this.Drag(screen);
            },
            /*MissingBlock.MBJoystick.Press end.*/

            /*MissingBlock.MBJoystick.Drag start.*/
            Drag: function (screen) {
                if (!this.IsHeld) {
                    return;
                }
                var max = this.Radius * this.knobRange;
                var d = this.Local(screen);
                if (d.length() > max) {
                    d = d.clone().normalize().$clone().scale( max );
                }
                if (UnityEngine.Component.op_Inequality(this.knob, null)) {
                    this.knob.anchoredPosition = d.$clone();
                }
                this.Direction = max > 0.0 ? d.$clone().scale( 1.0 / ( max ) ) : pc.Vec2.ZERO.clone();
            },
            /*MissingBlock.MBJoystick.Drag end.*/

            /*MissingBlock.MBJoystick.Release start.*/
            Release: function () {
                this.IsHeld = false;
                this.Direction = pc.Vec2.ZERO.clone();
                if (UnityEngine.Component.op_Inequality(this.knob, null)) {
                    this.knob.anchoredPosition = pc.Vec2.ZERO.clone();
                }
            },
            /*MissingBlock.MBJoystick.Release end.*/

            /*MissingBlock.MBJoystick.ShowKnob start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.MBJoystick
             * @memberof MissingBlock.MBJoystick
             * @param   {UnityEngine.Vector2}    normalized
             * @return  {void}
             */
            ShowKnob: function (normalized) {
                if (this.IsHeld || UnityEngine.Component.op_Equality(this.knob, null)) {
                    return;
                }
                this.knob.anchoredPosition = normalized.$clone().scale( this.Radius ).scale( this.knobRange );
            },
            /*MissingBlock.MBJoystick.ShowKnob end.*/


        }
    });
    /*MissingBlock.MBJoystick end.*/

    /*MissingBlock.MBTreasureFX start.*/
    /**
     * @public
     * @class MissingBlock.MBTreasureFX
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.MBTreasureFX", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Glow: 0,
                Rays: 0,
                Star: 0,
                DotYellow: 0,
                DotCyan: 0,
                DotGreen: 0,
                DotRed: 0,
                DotPink: 0,
                ConfettiYellow: 0,
                ConfettiBlue: 0,
                ConfettiGreen: 0,
                ConfettiRed: 0,
                Dust: 0,
                Cobweb: 0,
                Shard: 0,
                DotWhite: 0
            },
            ctors: {
                init: function () {
                    this.Glow = 0;
                    this.Rays = 1;
                    this.Star = 2;
                    this.DotYellow = 3;
                    this.DotCyan = 4;
                    this.DotGreen = 5;
                    this.DotRed = 6;
                    this.DotPink = 7;
                    this.ConfettiYellow = 8;
                    this.ConfettiBlue = 9;
                    this.ConfettiGreen = 10;
                    this.ConfettiRed = 11;
                    this.Dust = 12;
                    this.Cobweb = 13;
                    this.Shard = 14;
                    this.DotWhite = 15;
                }
            }
        },
        fields: {
            cam: null,
            diamond: null,
            quads: null,
            additive: null,
            alpha: null,
            riseHeight: 0,
            riseTime: 0,
            showTime: 0,
            spinSpeed: 0,
            diamondSize: 0,
            fireworks: 0,
            fireworkInterval: 0,
            burstSparks: 0,
            parts: null,
            pool: null,
            glow: null,
            rays: null,
            treasureOn: false,
            treasureT: 0,
            diamondBase: null
        },
        ctors: {
            init: function () {
                this.diamondBase = new UnityEngine.Vector3();
                this.quads = System.Array.init(16, null, UnityEngine.Mesh);
                this.riseHeight = 1.0;
                this.riseTime = 0.6;
                this.showTime = 2.2;
                this.spinSpeed = 120.0;
                this.diamondSize = 0.7;
                this.fireworks = 6;
                this.fireworkInterval = 0.28;
                this.burstSparks = 40;
                this.parts = new (System.Collections.Generic.List$1(MissingBlock.MBTreasureFX.P)).ctor();
                this.pool = System.Array.init(16, null, System.Collections.Generic.Stack$1(UnityEngine.GameObject));
            }
        },
        methods: {
            /*MissingBlock.MBTreasureFX.Awake start.*/
            Awake: function () {
                for (var i = 0; i < this.pool.length; i = (i + 1) | 0) {
                    this.pool[i] = new (System.Collections.Generic.Stack$1(UnityEngine.GameObject)).ctor();
                }
                if (UnityEngine.Component.op_Inequality(this.diamond, null)) {
                    this.diamond.gameObject.SetActive(false);
                }
            },
            /*MissingBlock.MBTreasureFX.Awake end.*/

            /*MissingBlock.MBTreasureFX.Get start.*/
            Get: function (tile) {
                var go;
                if (this.pool[tile].Count > 0) {
                    go = this.pool[tile].Pop();
                    go.SetActive(true);
                    return go;
                }
                go = new UnityEngine.GameObject.$ctor2("fx" + tile);
                go.transform.SetParent(this.transform, false);
                go.AddComponent(UnityEngine.MeshFilter).sharedMesh = this.quads[tile];
                var mr = go.AddComponent(UnityEngine.MeshRenderer);
                mr.sharedMaterial = (tile >= MissingBlock.MBTreasureFX.ConfettiYellow && tile <= MissingBlock.MBTreasureFX.Cobweb) ? this.alpha : this.additive;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                mr.receiveShadows = false;
                return go;
            },
            /*MissingBlock.MBTreasureFX.Get end.*/

            /*MissingBlock.MBTreasureFX.Put start.*/
            Put: function (tile, go) {
                go.SetActive(false);
                this.pool[tile].Push(go);
            },
            /*MissingBlock.MBTreasureFX.Put end.*/

            /*MissingBlock.MBTreasureFX.Spawn start.*/
            Spawn: function (tile, pos, vel, life, s0, s1, grav, spin, billboard) {
                var $t;
                if (spin === void 0) { spin = 0.0; }
                if (billboard === void 0) { billboard = true; }
                var go = this.Get(tile);
                var p = ($t = new MissingBlock.MBTreasureFX.P(), $t.t = go.transform, $t.v = vel.$clone(), $t.life = life, $t.s0 = s0, $t.s1 = s1, $t.grav = grav, $t.spin = spin, $t.billboard = billboard, $t);
                p.t.position = pos.$clone();
                p.t.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( s0 );
                p.t.rotation = new pc.Quat().setFromEulerAngles_Unity( UnityEngine.Random.Range$1(0.0, 360.0), UnityEngine.Random.Range$1(0.0, 360.0), 0 );
                go.name = Bridge.toString(tile);
                this.parts.add(p);
                return p;
            },
            /*MissingBlock.MBTreasureFX.Spawn end.*/

            /*MissingBlock.MBTreasureFX.Update start.*/
            Update: function () {
                var dt = UnityEngine.Time.deltaTime;
                var face = UnityEngine.Component.op_Inequality(this.cam, null) ? this.cam.transform.rotation.$clone() : pc.Quat.IDENTITY.clone();
                for (var i = (this.parts.Count - 1) | 0; i >= 0; i = (i - 1) | 0) {
                    var p = this.parts.getItem(i);
                    p.age += dt;
                    if (p.age >= p.life) {
                        this.Put(System.Int32.parse(p.t.gameObject.name), p.t.gameObject);
                        this.parts.removeAt(i);
                        continue;
                    }
                    p.v = p.v.$clone().add( pc.Vec3.DOWN.clone().clone().scale( p.grav ).clone().scale( dt ) );
                    p.v = p.v.$clone().clone().scale( 1.0 - 0.6 * dt ); // a little drag
                    p.t.position = p.t.position.$clone().add( p.v.$clone().clone().scale( dt ) );
                    var k = p.age / p.life;
                    p.t.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( pc.math.lerp(p.s0, p.s1, k) );
                    if (p.billboard) {
                        p.t.rotation = face.clone().mul( new pc.Quat().setFromEulerAngles_Unity( 0, 0, p.spin * p.age ) );
                    } else {
                        p.t.Rotate(p.spin * dt, p.spin * 0.7 * dt, 0, UnityEngine.Space.Self);
                    }
                }

                if (this.treasureOn && UnityEngine.Component.op_Inequality(this.diamond, null)) {
                    this.treasureT += dt;
                    this.diamond.Rotate(0, this.spinSpeed * dt, 0, UnityEngine.Space.World);
                    if (UnityEngine.Component.op_Inequality(this.glow, null)) {
                        var behind = this.diamond.position.$clone().add( (this.diamond.position.$clone().sub( this.cam.transform.position )).clone().normalize().$clone().clone().scale( 0.4 ) );
                        this.glow.position = behind.$clone();
                        this.glow.rotation = face.$clone();
                        this.glow.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (2.6 + 0.25 * Math.sin(this.treasureT * 6.0)) );
                        this.rays.position = behind.$clone().add( (this.cam.transform.position.$clone().sub( behind )).clone().normalize().$clone().clone().scale( 0.05 ) );
                        this.rays.rotation = face.clone().mul( new pc.Quat().setFromEulerAngles_Unity( 0, 0, this.treasureT * 25.0 ) );
                        this.rays.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (3.6 + 0.3 * Math.sin(this.treasureT * 3.0)) );
                    }
                }
            },
            /*MissingBlock.MBTreasureFX.Update end.*/

            /*MissingBlock.MBTreasureFX.PlayEmpty start.*/
            PlayEmpty: function (chestTop) {
                for (var i = 0; i < 9; i = (i + 1) | 0) {
                    var off = new pc.Vec3( UnityEngine.Random.Range$1(-0.7, 0.7), 0, UnityEngine.Random.Range$1(-0.25, 0.25) );
                    this.Spawn(MissingBlock.MBTreasureFX.Dust, chestTop.$clone().add( off ), new pc.Vec3( off.x * 0.5, UnityEngine.Random.Range$1(0.5, 1.0), off.z * 0.4 ), UnityEngine.Random.Range$1(0.7, 1.1), UnityEngine.Random.Range$1(0.18, 0.28), 0.02, -0.2, UnityEngine.Random.Range$1(-30.0, 30.0));
                }
            },
            /*MissingBlock.MBTreasureFX.PlayEmpty end.*/

            /*MissingBlock.MBTreasureFX.PlayTreasure start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.MBTreasureFX
             * @memberof MissingBlock.MBTreasureFX
             * @param   {UnityEngine.Vector3}    chestTop    
             * @param   {System.Action}          onShown
             * @return  {void}
             */
            PlayTreasure: function (chestTop, onShown) {
                this.StartCoroutine$1(this.TreasureRoutine(chestTop, onShown));
            },
            /*MissingBlock.MBTreasureFX.PlayTreasure end.*/

            /*MissingBlock.MBTreasureFX.TreasureRoutine start.*/
            TreasureRoutine: function (chestTop, onShown) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $t,
                    from,
                    t,
                    nextStar,
                    nextFirework,
                    fired,
                    shown,
                    o,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.diamond.gameObject.SetActive(true);
                                        this.diamond.position = chestTop.$clone().sub( pc.Vec3.UP.clone().clone().scale( 0.3 ) );
                                        this.diamond.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( 0.2 );
                                        this.diamondBase = chestTop.$clone().add( pc.Vec3.UP.clone().clone().scale( this.riseHeight ) );
                                        this.treasureOn = true;
                                        this.treasureT = 0.0;

                                        this.glow = this.Get(MissingBlock.MBTreasureFX.Glow).transform;
                                        this.rays = this.Get(MissingBlock.MBTreasureFX.Rays).transform;
                                        this.glow.localScale = ($t = pc.Vec3.ZERO.clone(), this.rays.localScale = $t.$clone(), $t);

                                        // light beams shooting up out of the chest
                                        for (var i = 0; i < 10; i = (i + 1) | 0) {
                                            this.Spawn(MissingBlock.MBTreasureFX.DotYellow, chestTop.$clone().add( new pc.Vec3( UnityEngine.Random.Range$1(-0.7, 0.7), 0, UnityEngine.Random.Range$1(-0.25, 0.25) ) ), pc.Vec3.UP.clone().clone().scale( UnityEngine.Random.Range$1(2.0, 3.5) ), 0.6, 0.5, 0.1, 0.0);
                                        }

                                        from = this.diamond.position.$clone();
                                        $enumerator.current = MissingBlock.Tween.Run(this.riseTime, Bridge.fn.bind(this, function (k) {
                                            this.diamond.position = new pc.Vec3().lerpUnclamped( from, this.diamondBase, k );
                                            this.diamond.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( UnityEngine.Mathf.LerpUnclamped(0.2, this.diamondSize, k) );
                                        }), MissingBlock.Tween.EaseOutBack);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.SparkFountain(chestTop.$clone().add( pc.Vec3.UP.clone().clone().scale( 0.3 ) ));
                                        t = 0.0;
                                        nextStar = 0.0;
                                        nextFirework = 0.0;
                                        fired = 0;
                                        shown = false;
                                    $step = 2;
                                    continue;
                                }
                                case 2: {
                                    if ( this.treasureOn ) {
                                            $step = 3;
                                            continue;
                                        } 
                                        $step = 5;
                                        continue;
                                }
                                case 3: {
                                    t += UnityEngine.Time.deltaTime;
                                        this.diamond.position = this.diamondBase.$clone().add( pc.Vec3.UP.clone().clone().scale( Math.sin(t * 3.0) ).clone().scale( 0.06 ) );
                                        if (t >= nextStar) {
                                            nextStar = t + (shown ? 0.25 : 0.12);
                                            o = UnityEngine.Random.onUnitSphere.$clone().clone().scale( UnityEngine.Random.Range$1(0.4, 0.8) );
                                            this.Spawn(MissingBlock.MBTreasureFX.Star, this.diamond.position.$clone().add( o ), pc.Vec3.ZERO.clone(), 0.5, 0.4, 0.0, 0.0, 90.0);
                                            if (!shown) {
                                                this.Spawn(MissingBlock.MBTreasureFX.Shard, this.diamond.position.$clone().add( o.$clone().clone().scale( 0.6 ) ), o.$clone().clone().scale( 1.2 ), 0.7, 0.16, 0.0, 0.5, 200.0);
                                            }
                                        }
                                        if (fired < this.fireworks && t >= nextFirework) {
                                            fired = (fired + 1) | 0;
                                            nextFirework = t + this.fireworkInterval;
                                            this.StartCoroutine$1(this.Firework(chestTop.$clone().add( new pc.Vec3( UnityEngine.Random.Range$1(-0.7, 0.7), 0.2, UnityEngine.Random.Range$1(-0.2, 0.2) ) )));
                                        }
                                        if (!shown && t >= this.showTime) {
                                            shown = true;
                                            if (!Bridge.staticEquals(onShown, null)) {
                                                onShown();
                                            }
                                        }
                                        $enumerator.current = null;
                                        $step = 4;
                                        return true;
                                }
                                case 4: {
                                    
                                        $step = 2;
                                        continue;
                                }
                                case 5: {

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
            /*MissingBlock.MBTreasureFX.TreasureRoutine end.*/

            /*MissingBlock.MBTreasureFX.SparkFountain start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.MBTreasureFX
             * @memberof MissingBlock.MBTreasureFX
             * @param   {UnityEngine.Vector3}    at
             * @return  {void}
             */
            SparkFountain: function (at) {
                for (var i = 0; i < 30; i = (i + 1) | 0) {
                    var dir = new pc.Vec3( UnityEngine.Random.Range$1(-1.0, 1.0), UnityEngine.Random.Range$1(1.6, 2.6), UnityEngine.Random.Range$1(-0.5, 0.5) ).clone().normalize().$clone();
                    var tile = i % 3 === 0 ? MissingBlock.MBTreasureFX.DotWhite : ((MissingBlock.MBTreasureFX.DotYellow + UnityEngine.Random.Range(0, 5)) | 0);
                    this.Spawn(tile, at, dir.$clone().clone().scale( UnityEngine.Random.Range$1(4.0, 6.5) ), UnityEngine.Random.Range$1(0.8, 1.2), 0.4, 0.05, 5.0);
                }
                this.Spawn(MissingBlock.MBTreasureFX.Glow, at, pc.Vec3.ZERO.clone(), 0.4, 3.0, 0.3, 0.0);
            },
            /*MissingBlock.MBTreasureFX.SparkFountain end.*/

            /*MissingBlock.MBTreasureFX.Firework start.*/
            Firework: function (from) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    color,
                    pos,
                    vel,
                    t,
                    life,
                    rocket,
                    color2,
                    d,
                    tile,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    color = (MissingBlock.MBTreasureFX.DotYellow + UnityEngine.Random.Range(0, 5)) | 0;
                                        pos = from.$clone();
                                        vel = new pc.Vec3( UnityEngine.Random.Range$1(-1.6, 1.6), UnityEngine.Random.Range$1(4.6, 5.6), UnityEngine.Random.Range$1(0.2, 0.8) ); // stays inside the view, slightly behind the chest
                                        t = 0.0;
                                        life = UnityEngine.Random.Range$1(0.42, 0.55);
                                        rocket = this.Spawn(MissingBlock.MBTreasureFX.DotWhite, pos, pc.Vec3.ZERO.clone(), life + 0.05, 0.35, 0.35, 0.0);
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( t < life ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    t += UnityEngine.Time.deltaTime;
                                        vel = vel.$clone().add( pc.Vec3.DOWN.clone().clone().scale( 6.0 ).clone().scale( UnityEngine.Time.deltaTime ) );
                                        pos = pos.$clone().add( vel.$clone().clone().scale( UnityEngine.Time.deltaTime ) );
                                        rocket.t.position = pos.$clone();
                                        this.Spawn(color, pos, pc.Vec3.ZERO.clone(), 0.35, 0.25, 0.0, 0.0); // trail
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 4: {
                                    // burst
                                        color2 = (MissingBlock.MBTreasureFX.DotYellow + UnityEngine.Random.Range(0, 5)) | 0;
                                        for (var i = 0; i < this.burstSparks; i = (i + 1) | 0) {
                                            d = UnityEngine.Random.onUnitSphere.$clone();
                                            tile = i % 4 === 0 ? MissingBlock.MBTreasureFX.DotWhite : (i % 4 === 1 ? color2 : color);
                                            this.Spawn(tile, pos, d.$clone().clone().scale( UnityEngine.Random.Range$1(2.2, 3.4) ), UnityEngine.Random.Range$1(0.9, 1.4), 0.42, 0.05, 2.2);
                                        }
                                        for (var i1 = 0; i1 < 6; i1 = (i1 + 1) | 0) {
                                            this.Spawn(MissingBlock.MBTreasureFX.Star, pos.$clone().add( UnityEngine.Random.insideUnitSphere.$clone().clone().scale( 0.8 ) ), pc.Vec3.ZERO.clone(), 0.5, 0.6, 0.0, 0.0, 90.0);
                                        }
                                        this.Spawn(MissingBlock.MBTreasureFX.Glow, pos, pc.Vec3.ZERO.clone(), 0.35, 2.5, 0.2, 0.0);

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
            /*MissingBlock.MBTreasureFX.Firework end.*/

            /*MissingBlock.MBTreasureFX.FlyDiamondTo start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.MBTreasureFX
             * @memberof MissingBlock.MBTreasureFX
             * @param   {UnityEngine.Vector2}               screenPos    
             * @param   {number}                            duration
             * @return  {System.Collections.IEnumerator}
             */
            FlyDiamondTo: function (screenPos, duration) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    a,
                    b,
                    ctrl,
                    s0,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.treasureOn = false;
                                        if (UnityEngine.Component.op_Inequality(this.glow, null)) {
                                            this.Put(MissingBlock.MBTreasureFX.Glow, this.glow.gameObject);
                                            this.Put(MissingBlock.MBTreasureFX.Rays, this.rays.gameObject);
                                            this.glow = (this.rays = null);
                                        }
                                        a = this.diamond.position.$clone();
                                        b = this.cam.ScreenPointToRay(UnityEngine.Vector3.FromVector2(screenPos)).GetPoint(1.2);
                                        ctrl = (a.$clone().add( b )).clone().scale( 0.5 ).add( pc.Vec3.UP.clone().clone().scale( 0.8 ) );
                                        s0 = this.diamond.localScale.x;
                                        $enumerator.current = MissingBlock.Tween.Run(duration, Bridge.fn.bind(this, function (k) {
                                            this.diamond.position = a.clone().scale( (1 - k) * (1 - k) ).add( ctrl.clone().scale( 2 * (1 - k) * k ) ).add( b.clone().scale( k * k ) );
                                            this.diamond.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( pc.math.lerp(s0, 0.06, k) );
                                            this.diamond.Rotate(0, 720.0 * UnityEngine.Time.deltaTime, 0, UnityEngine.Space.World);
                                        }), MissingBlock.Tween.EaseInCubic);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.diamond.gameObject.SetActive(false);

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
            /*MissingBlock.MBTreasureFX.FlyDiamondTo end.*/


        }
    });
    /*MissingBlock.MBTreasureFX end.*/

    /*MissingBlock.MBTreasureFX+P start.*/
    Bridge.define("MissingBlock.MBTreasureFX.P", {
        $kind: 1002,
        fields: {
            t: null,
            v: null,
            age: 0,
            life: 0,
            s0: 0,
            s1: 0,
            spin: 0,
            grav: 0,
            billboard: false
        },
        ctors: {
            init: function () {
                this.v = new UnityEngine.Vector3();
            }
        }
    });
    /*MissingBlock.MBTreasureFX+P end.*/

    /*MissingBlock.PlayerController start.*/
    /**
     * @public
     * @class MissingBlock.PlayerController
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.PlayerController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            cam: null,
            armPivot: null,
            joystick: null,
            input: null,
            moveSpeed: 0,
            bodyRadius: 0,
            stepHeight: 0,
            boundsMin: null,
            boundsMax: null,
            lookSensitivity: 0,
            lookSmoothing: 0,
            minPitch: 0,
            maxPitch: 0,
            bobAmount: 0,
            bobSpeed: 0,
            interactRange: 0,
            aimRadius: 0,
            chests: null,
            ControlEnabled: false,
            yaw: 0,
            pitch: 0,
            targetYaw: 0,
            targetPitch: 0,
            bobT: 0,
            camBase: null,
            armBase: null,
            landscapeArmOffset: null,
            armBaseRot: null,
            armAnim: null,
            movedOnce: false,
            groundY: 0
        },
        events: {
            OnChestTapped: null,
            OnMoved: null
        },
        props: {
            ArmBase: {
                get: function () {
                    return UnityEngine.Screen.width > UnityEngine.Screen.height ? this.armBase.$clone().add( this.landscapeArmOffset ) : this.armBase.$clone();
                }
            }
        },
        ctors: {
            init: function () {
                this.boundsMin = new UnityEngine.Vector2();
                this.boundsMax = new UnityEngine.Vector2();
                this.camBase = new UnityEngine.Vector3();
                this.armBase = new UnityEngine.Vector3();
                this.landscapeArmOffset = new UnityEngine.Vector3();
                this.armBaseRot = new UnityEngine.Quaternion();
                this.moveSpeed = 4.0;
                this.bodyRadius = 0.3;
                this.stepHeight = 0.55;
                this.boundsMin = new pc.Vec2( -9.0, -9.0 );
                this.boundsMax = new pc.Vec2( 5.0, 5.0 );
                this.lookSensitivity = 0.18;
                this.lookSmoothing = 14.0;
                this.minPitch = -35.0;
                this.maxPitch = 50.0;
                this.bobAmount = 0.035;
                this.bobSpeed = 9.0;
                this.interactRange = 8.0;
                this.aimRadius = 0.22;
                this.ControlEnabled = true;
                this.landscapeArmOffset = new pc.Vec3( 0.12, 0.07, 0.0 );
            }
        },
        methods: {
            /*MissingBlock.PlayerController.Awake start.*/
            Awake: function () {
                if (!UnityEngine.Object.op_Implicit(this.cam)) {
                    this.cam = this.GetComponentInChildren(UnityEngine.Camera);
                }
                this.yaw = (this.targetYaw = this.transform.eulerAngles.y);
                this.pitch = (this.targetPitch = this.cam.transform.localEulerAngles.x);
                if (this.pitch > 180.0) {
                    this.pitch -= 360.0;
                }
                this.targetPitch = this.pitch;
                this.camBase = this.cam.transform.localPosition.$clone();
                this.groundY = this.transform.position.y;
                if (UnityEngine.Object.op_Implicit(this.armPivot)) {
                    this.armBase = this.armPivot.localPosition.$clone();
                    this.armBaseRot = this.armPivot.localRotation.$clone();
                }
            },
            /*MissingBlock.PlayerController.Awake end.*/

            /*MissingBlock.PlayerController.Start start.*/
            Start: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    this.input.addOnTap(Bridge.fn.cacheBind(this, this.OnLookTap));
                }
            },
            /*MissingBlock.PlayerController.Start end.*/

            /*MissingBlock.PlayerController.Update start.*/
            Update: function () {
                // --- look
                if (UnityEngine.MonoBehaviour.op_Inequality(this.input, null) && !this.ControlEnabled) {
                    this.input.ConsumeLookDelta();
                }
                if (this.ControlEnabled && UnityEngine.MonoBehaviour.op_Inequality(this.input, null)) {
                    var d = this.input.ConsumeLookDelta().scale( 1.0 / ( MissingBlock.MBInput.PixelScale ) );
                    this.targetYaw += d.x * this.lookSensitivity;
                    this.targetPitch = Math.max(this.minPitch, Math.min(this.targetPitch - d.y * this.lookSensitivity, this.maxPitch));
                }
                var s = 1.0 - UnityEngine.Mathf.Exp(-this.lookSmoothing * UnityEngine.Time.deltaTime);
                this.yaw = pc.math.lerp(this.yaw, this.targetYaw, s);
                this.pitch = pc.math.lerp(this.pitch, this.targetPitch, s);
                this.transform.rotation = new pc.Quat().setFromEulerAngles_Unity( 0, this.yaw, 0 );
                this.cam.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( this.pitch, 0, 0 );

                // --- move
                var dir = (this.ControlEnabled && UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) ? this.joystick.Direction.$clone() : pc.Vec2.ZERO.clone();
                var planar = (this.transform.right.$clone().clone().scale( dir.x ).add( this.transform.forward.$clone().clone().scale( dir.y ) )).clone().scale( this.moveSpeed );
                var delta = planar.$clone().clone().scale( UnityEngine.Time.deltaTime );
                var p = this.transform.position.$clone();
                p = this.TryMove(p, new pc.Vec3( delta.x, 0, 0 )); // axis-separated so we slide along obstacles
                p = this.TryMove(p, new pc.Vec3( 0, 0, delta.z ));
                p.x = Math.max(this.boundsMin.x, Math.min(p.x, this.boundsMax.x));
                p.z = Math.max(this.boundsMin.y, Math.min(p.z, this.boundsMax.y));
                p.y = this.GroundY(p);
                this.transform.position = p.$clone();
                if (planar.lengthSq() > 0.01 && !this.movedOnce) {
                    this.movedOnce = true;
                    !Bridge.staticEquals(this.OnMoved, null) ? this.OnMoved() : null;
                }

                // --- head bob + arm sway
                var speed01 = Math.max(0, Math.min(1, planar.length() / this.moveSpeed));
                this.bobT += UnityEngine.Time.deltaTime * this.bobSpeed * UnityEngine.Mathf.Max(0.25, speed01);
                var bob = Math.sin(this.bobT) * this.bobAmount * speed01;
                this.cam.transform.localPosition = this.camBase.$clone().add( new pc.Vec3( Math.cos(this.bobT * 0.5) * this.bobAmount * 0.5 * speed01, bob, 0 ) );
                if (UnityEngine.Object.op_Implicit(this.armPivot) && this.armAnim == null) {
                    this.armPivot.localPosition = this.ArmBase.$clone().add( new pc.Vec3( Math.cos(this.bobT * 0.5) * 0.02 * speed01, Math.sin(this.bobT) * 0.02 * speed01 + Math.sin(UnityEngine.Time.time * 1.5) * 0.004, 0 ) );
                }
            },
            /*MissingBlock.PlayerController.Update end.*/

            /*MissingBlock.PlayerController.TryMove start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @param   {UnityEngine.Vector3}    pos      
             * @param   {UnityEngine.Vector3}    delta
             * @return  {UnityEngine.Vector3}
             */
            TryMove: function (pos, delta) {
                var dist = delta.length();
                if (dist < 1E-05) {
                    return pos.$clone();
                }
                var dir = delta.$clone().scale( 1.0 / ( dist ) );
                var heights = System.Array.init([0.3, 0.8], System.Single);
                for (var i = 0; i < heights.length; i = (i + 1) | 0) {
                    var hit = { v : new UnityEngine.RaycastHit() };
                    if (UnityEngine.Physics.Raycast$3(pos.$clone().add( pc.Vec3.UP.clone().clone().scale( heights[i] ) ), dir, hit, dist + this.bodyRadius) && Bridge.is(hit.v.collider, UnityEngine.BoxCollider)) {
                        return pos.$clone();
                    }
                }
                return pos.$clone().add( delta );
            },
            /*MissingBlock.PlayerController.TryMove end.*/

            /*MissingBlock.PlayerController.GroundY start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @param   {UnityEngine.Vector3}    pos
             * @return  {number}
             */
            GroundY: function (pos) {
                return this.groundY;
            },
            /*MissingBlock.PlayerController.GroundY end.*/

            /*MissingBlock.PlayerController.OnLookTap start.*/
            OnLookTap: function (screenPos) {
                if (!this.ControlEnabled) {
                    return;
                }
                this.SwingArm();
                var chest = this.PickChest(screenPos);
                if (UnityEngine.MonoBehaviour.op_Inequality(chest, null) && !Bridge.staticEquals(this.OnChestTapped, null)) {
                    this.OnChestTapped(chest);
                }
            },
            /*MissingBlock.PlayerController.OnLookTap end.*/

            /*MissingBlock.PlayerController.ChestUnderCrosshair start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @return  {MissingBlock.Chest}
             */
            ChestUnderCrosshair: function () {
                if (this.chests == null || this.chests.length === 0) {
                    this.chests = UnityEngine.Object.FindObjectsOfType(MissingBlock.Chest);
                }
                var center = new pc.Vec2( UnityEngine.Screen.width * 0.5, UnityEngine.Screen.height * 0.5 );
                var radius = UnityEngine.Mathf.Min(UnityEngine.Screen.width, UnityEngine.Screen.height) * this.aimRadius;
                var best = null;
                var bestD = 3.40282347E+38;
                for (var i = 0; i < this.chests.length; i = (i + 1) | 0) {
                    var c = this.chests[i];
                    if (UnityEngine.MonoBehaviour.op_Equality(c, null) || c.WasOpened || !this.InRange(c)) {
                        continue;
                    }
                    var sp = this.cam.WorldToScreenPoint(c.transform.position.$clone().add( pc.Vec3.UP.clone().clone().scale( 0.45 ) ));
                    if (sp.z <= 0.0) {
                        continue;
                    }
                    var d = (new pc.Vec2( sp.x, sp.y ).sub( center )).length();
                    if (d <= radius && d < bestD) {
                        bestD = d;
                        best = c;
                    }
                }
                return best;
            },
            /*MissingBlock.PlayerController.ChestUnderCrosshair end.*/

            /*MissingBlock.PlayerController.PickChest start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @param   {UnityEngine.Vector2}    tap
             * @return  {MissingBlock.Chest}
             */
            PickChest: function (tap) {
                if (this.chests == null || this.chests.length === 0) {
                    this.chests = UnityEngine.Object.FindObjectsOfType(MissingBlock.Chest);
                }
                var center = new pc.Vec2( UnityEngine.Screen.width * 0.5, UnityEngine.Screen.height * 0.5 );
                var radius = UnityEngine.Mathf.Min(UnityEngine.Screen.width, UnityEngine.Screen.height) * this.aimRadius;
                var best = null;
                var bestD = 3.40282347E+38;

                var hit = { v : new UnityEngine.RaycastHit() };
                if (UnityEngine.Physics.Raycast$1(this.cam.ScreenPointToRay(UnityEngine.Vector3.FromVector2(tap)), hit, 30.0)) {
                    var c = hit.v.collider.GetComponentInParent(MissingBlock.Chest);
                    if (UnityEngine.MonoBehaviour.op_Inequality(c, null) && !c.WasOpened) {
                        return c;
                    }
                }
                for (var i = 0; i < this.chests.length; i = (i + 1) | 0) {
                    var c1 = this.chests[i];
                    if (UnityEngine.MonoBehaviour.op_Equality(c1, null) || c1.WasOpened) {
                        continue;
                    }
                    var sp = this.cam.WorldToScreenPoint(c1.transform.position.$clone().add( pc.Vec3.UP.clone().clone().scale( 0.45 ) ));
                    if (sp.z <= 0.0) {
                        continue;
                    }
                    var p = new pc.Vec2( sp.x, sp.y );
                    var d = UnityEngine.Mathf.Min((p.$clone().sub( center )).length(), (p.$clone().sub( tap )).length());
                    if (d <= radius && d < bestD) {
                        bestD = d;
                        best = c1;
                    }
                }
                return best;
            },
            /*MissingBlock.PlayerController.PickChest end.*/

            /*MissingBlock.PlayerController.InRange start.*/
            InRange: function (c) {
                return pc.Vec3.distance( this.transform.position, c.transform.position ) <= this.interactRange;
            },
            /*MissingBlock.PlayerController.InRange end.*/

            /*MissingBlock.PlayerController.SwingArm start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @return  {void}
             */
            SwingArm: function () {
                if (!UnityEngine.Object.op_Implicit(this.armPivot)) {
                    return;
                }
                if (this.armAnim != null) {
                    this.StopCoroutine$2(this.armAnim);
                }
                this.armAnim = this.StartCoroutine$1(this.SwingRoutine());
            },
            /*MissingBlock.PlayerController.SwingArm end.*/

            /*MissingBlock.PlayerController.SwingRoutine start.*/
            SwingRoutine: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    $enumerator.current = MissingBlock.Tween.Run(0.28, Bridge.fn.bind(this, function (k) {
                                            var a = Math.sin(k * UnityEngine.Mathf.PI);
                                            this.armPivot.localRotation = this.armBaseRot.clone().mul( new pc.Quat().setFromEulerAngles_Unity( -55.0 * a, 10.0 * a, 0 ) );
                                            this.armPivot.localPosition = this.ArmBase.$clone().add( new pc.Vec3( -0.08 * a, 0.05 * a, 0.04 * a ) );
                                        }));
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.armPivot.localRotation = this.armBaseRot.$clone();
                                        this.armPivot.localPosition = this.ArmBase.$clone();
                                        this.armAnim = null;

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
            /*MissingBlock.PlayerController.SwingRoutine end.*/

            /*MissingBlock.PlayerController.LookAt start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.PlayerController
             * @memberof MissingBlock.PlayerController
             * @param   {UnityEngine.Vector3}    world       
             * @param   {number}                 duration
             * @return  {void}
             */
            LookAt: function (world, duration) {
                if (duration === void 0) { duration = 0.3; }
                var d = world.$clone().sub( this.cam.transform.position );
                var ty = Math.atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
                var tp = -Math.atan2(d.y, new pc.Vec2( d.x, d.z ).length()) * UnityEngine.Mathf.Rad2Deg;
                this.targetYaw = ty;
                this.targetPitch = Math.max(this.minPitch, Math.min(tp, this.maxPitch));
            },
            /*MissingBlock.PlayerController.LookAt end.*/


        }
    });
    /*MissingBlock.PlayerController end.*/

    /*MissingBlock.TextBorder start.*/
    /**
     * @public
     * @class MissingBlock.TextBorder
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.TextBorder", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            copies: null,
            label: null,
            lastText: null,
            lastSize: 0,
            lastFont: null
        },
        methods: {
            /*MissingBlock.TextBorder.OnEnable start.*/
            OnEnable: function () {
                this.label = this.GetComponent(UnityEngine.UI.Text);
                this.Sync(true);
            },
            /*MissingBlock.TextBorder.OnEnable end.*/

            /*MissingBlock.TextBorder.LateUpdate start.*/
            LateUpdate: function () {
                this.Sync(false);
            },
            /*MissingBlock.TextBorder.LateUpdate end.*/

            /*MissingBlock.TextBorder.Sync start.*/
            Sync: function (force) {
                var $t;
                if (!UnityEngine.Object.op_Implicit(this.label) || this.copies == null) {
                    return;
                }
                if (!force && Bridge.referenceEquals(this.label.text, this.lastText) && this.label.fontSize === this.lastSize && Bridge.referenceEquals(this.label.font, this.lastFont)) {
                    return;
                }
                this.lastText = this.label.text;
                this.lastSize = this.label.fontSize;
                this.lastFont = this.label.font;
                $t = Bridge.getEnumerator(this.copies);
                try {
                    while ($t.moveNext()) {
                        var c = $t.Current;
                        if (!UnityEngine.Object.op_Implicit(c)) {
                            continue;
                        }
                        c.text = this.label.text;
                        c.fontSize = this.label.fontSize;
                        c.font = this.label.font;
                        c.alignment = this.label.alignment;
                        c.fontStyle = this.label.fontStyle;
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
            },
            /*MissingBlock.TextBorder.Sync end.*/


        }
    });
    /*MissingBlock.TextBorder end.*/

    /*MissingBlock.TutorialGuide start.*/
    /**
     * @public
     * @class MissingBlock.TutorialGuide
     * @augments UnityEngine.MonoBehaviour
     */
    Bridge.define("MissingBlock.TutorialGuide", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            assets: null,
            cam: null,
            joystick: null,
            idleReshow: 0,
            arrowHeight: 0,
            handleOrbitRadius: 0,
            handOffset: null,
            handScale: 0,
            lookPath: null,
            lookPathSprite: null,
            lookDim: null,
            lookDimAlpha: 0,
            lookCurve: null,
            lookSpeed: 0,
            hand: null,
            textRect: null,
            textAboveJoystick: 0,
            tapTextY: 0,
            textAnchorMin: null,
            textAnchorMax: null,
            textPos: null,
            textSaved: false,
            text: null,
            moveTextRect: null,
            MoveHint: false,
            arrow: null,
            Current: 0,
            TargetChest: null,
            hiddenAt: 0,
            pending: 0,
            t: 0,
            blockRect: null
        },
        props: {
            canvasScale: {
                get: function () {
                    return UnityEngine.Object.op_Implicit(this.hand) && UnityEngine.Object.op_Implicit(this.hand.parent) ? this.hand.parent.lossyScale.x : 1.0;
                }
            }
        },
        ctors: {
            init: function () {
                this.handOffset = new UnityEngine.Vector2();
                this.lookCurve = new UnityEngine.Vector2();
                this.textAnchorMin = new UnityEngine.Vector2();
                this.textAnchorMax = new UnityEngine.Vector2();
                this.textPos = new UnityEngine.Vector2();
                this.idleReshow = 3.0;
                this.arrowHeight = 1.05;
                this.handleOrbitRadius = 70.0;
                this.handOffset = new pc.Vec2( 10.0, -10.0 );
                this.handScale = 0.65;
                this.lookDimAlpha = 0.55;
                this.lookCurve = new pc.Vec2( 0.461, 0.411 );
                this.lookSpeed = 2.2;
                this.textAboveJoystick = -10.0;
                this.tapTextY = 0.68;
                this.hiddenAt = -1.0;
            }
        },
        methods: {
            /*MissingBlock.TutorialGuide.Awake start.*/
            Awake: function () {
                if (UnityEngine.Object.op_Implicit(this.hand)) {
                    this.Set(MissingBlock.TutorialGuide.Phase.None);
                }
            },
            /*MissingBlock.TutorialGuide.Awake end.*/

            /*MissingBlock.TutorialGuide.Build start.*/
            Build: function (canvas) {
                this.text = MissingBlock.UIKit.ShadowText("TutoText", canvas, "", this.assets.font, 48, new pc.Color( 1, 1, 1, 1 ), new pc.Vec2( 1000, 140 ), pc.Vec2.ZERO.clone(), UnityEngine.TextAnchor.MiddleCenter, new pc.Vec2( 0.5, 0.27 ), new pc.Vec2( 0.5, 0.5 ));
                this.textRect = Bridge.cast(this.text.transform.parent, UnityEngine.RectTransform); // container (label + black border copies)
                // fingertip of the hand sprite is near its top-left corner
                this.hand = MissingBlock.UIKit.Image("Hand", canvas, this.assets.hand, new pc.Vec2( 230, 270 ), pc.Vec2.ZERO.clone(), null, new pc.Vec2( 0.12, 0.95 )).rectTransform;
                this.hand.SetAsLastSibling();

                // arrow above the target chest (UI, pointing down)
                this.arrow = MissingBlock.UIKit.Image("ChestArrow", canvas, this.assets.arrow, new pc.Vec2( 110, 110 ), pc.Vec2.ZERO.clone(), null, new pc.Vec2( 0.5, 1.0 )).rectTransform; // pivot = arrow tip
                this.arrow.localEulerAngles = new pc.Vec3( 0, 0, 180.0 );
                this.arrow.SetSiblingIndex(this.hand.GetSiblingIndex());
                this.BuildLookPath(canvas);
                this.BuildLookDim(canvas);
                this.BuildMoveText(canvas);
                this.Set(MissingBlock.TutorialGuide.Phase.None);
            },
            /*MissingBlock.TutorialGuide.Build end.*/

            /*MissingBlock.TutorialGuide.BuildLookPath start.*/
            BuildLookPath: function (canvas) {
                var $t;
                if (UnityEngine.Object.op_Implicit(this.lookPath) || !UnityEngine.Object.op_Implicit(this.lookPathSprite)) {
                    return;
                }
                var img = MissingBlock.UIKit.Image("LookPath", canvas, this.lookPathSprite, new pc.Vec2( 620, 271 ), pc.Vec2.ZERO.clone(), null, new pc.Vec2( 0.5, 0.5 ));
                img.raycastTarget = false;
                this.lookPath = img.rectTransform;
                this.lookPath.anchorMin = ($t = new pc.Vec2( 0.5, 0.5 ), this.lookPath.anchorMax = $t.$clone(), $t);
                this.lookPath.anchoredPosition = pc.Vec2.ZERO.clone();
                this.lookPath.SetSiblingIndex(this.hand.GetSiblingIndex());
            },
            /*MissingBlock.TutorialGuide.BuildLookPath end.*/

            /*MissingBlock.TutorialGuide.BuildLookDim start.*/
            BuildLookDim: function (canvas) {
                var $t;
                if (UnityEngine.Object.op_Implicit(this.lookDim)) {
                    return;
                }
                var go = new UnityEngine.GameObject.$ctor4("LookDim", [UnityEngine.RectTransform, UnityEngine.UI.Image]);
                var rt = Bridge.cast(go.transform, UnityEngine.RectTransform);
                rt.SetParent(canvas, false);
                rt.anchorMin = pc.Vec2.ZERO.clone();
                rt.anchorMax = pc.Vec2.ONE.clone();
                rt.offsetMin = ($t = pc.Vec2.ZERO.clone(), rt.offsetMax = $t.$clone(), $t);
                this.lookDim = go.GetComponent(UnityEngine.UI.Image);
                this.lookDim.color = new pc.Color( 0.0, 0.0, 0.0, this.lookDimAlpha );
                this.lookDim.raycastTarget = false;
                rt.SetSiblingIndex(UnityEngine.Object.op_Implicit(this.lookPath) ? this.lookPath.GetSiblingIndex() : this.hand.GetSiblingIndex());
            },
            /*MissingBlock.TutorialGuide.BuildLookDim end.*/

            /*MissingBlock.TutorialGuide.BuildMoveText start.*/
            BuildMoveText: function (canvas) {
                if (UnityEngine.Object.op_Implicit(this.moveTextRect)) {
                    return;
                }
                var t = MissingBlock.UIKit.ShadowText("MoveText", canvas, "Drag to move", this.assets.font, 48, new pc.Color( 1, 1, 1, 1 ), new pc.Vec2( 1000, 140 ), pc.Vec2.ZERO.clone(), UnityEngine.TextAnchor.MiddleCenter, new pc.Vec2( 0.5, 0.27 ), new pc.Vec2( 0.5, 0.5 ));
                this.moveTextRect = Bridge.cast(t.transform.parent, UnityEngine.RectTransform);
                this.moveTextRect.SetSiblingIndex(this.textRect.GetSiblingIndex());
                this.moveTextRect.gameObject.SetActive(false);
            },
            /*MissingBlock.TutorialGuide.BuildMoveText end.*/

            /*MissingBlock.TutorialGuide.SetMoveHint start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.TutorialGuide
             * @memberof MissingBlock.TutorialGuide
             * @param   {boolean}    on
             * @return  {void}
             */
            SetMoveHint: function (on) {
                var $t;
                if (this.MoveHint === on) {
                    return;
                }
                this.MoveHint = on;
                if (UnityEngine.Object.op_Implicit(this.moveTextRect)) {
                    this.moveTextRect.gameObject.SetActive(on);
                    if (on && UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                        var j = Bridge.cast(this.joystick.transform, UnityEngine.RectTransform);
                        this.moveTextRect.anchorMin = j.anchorMin.$clone();
                        this.moveTextRect.anchorMax = j.anchorMax.$clone();
                        // left-aligned with the joystick's left edge so the text never runs off screen
                        var left = j.anchoredPosition.x - j.rect.width * j.pivot.x;
                        this.moveTextRect.anchoredPosition = new pc.Vec2( left + this.moveTextRect.rect.width * 0.5, j.anchoredPosition.y + j.rect.height * (1.0 - j.pivot.y) + this.textAboveJoystick + this.moveTextRect.rect.height * 0.5 );
                        $t = Bridge.getEnumerator(this.moveTextRect.GetComponentsInChildren$1(UnityEngine.UI.Text, true));
                        try {
                            while ($t.moveNext()) {
                                var tx = $t.Current;
                                tx.alignment = UnityEngine.TextAnchor.MiddleLeft;
                            }
                        } finally {
                            if (Bridge.is($t, System.IDisposable)) {
                                $t.System$IDisposable$Dispose();
                            }
                        }
                    }
                }
                if (!on && UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                    this.joystick.ShowKnob(pc.Vec2.ZERO.clone());
                }
            },
            /*MissingBlock.TutorialGuide.SetMoveHint end.*/

            /*MissingBlock.TutorialGuide.Set start.*/
            Set: function (p) {
                this.Current = p;
                this.t = 0;
                var any = p !== MissingBlock.TutorialGuide.Phase.None;
                this.hand.gameObject.SetActive(p === MissingBlock.TutorialGuide.Phase.Tap || p === MissingBlock.TutorialGuide.Phase.Block || p === MissingBlock.TutorialGuide.Phase.Collect || p === MissingBlock.TutorialGuide.Phase.Look);
                this.textRect.gameObject.SetActive(any && p !== MissingBlock.TutorialGuide.Phase.Move);
                this.PlaceText(p);
                if (UnityEngine.Object.op_Implicit(this.arrow)) {
                    this.arrow.gameObject.SetActive(p === MissingBlock.TutorialGuide.Phase.Move || p === MissingBlock.TutorialGuide.Phase.Tap);
                }
                if (UnityEngine.Object.op_Implicit(this.lookPath)) {
                    this.lookPath.gameObject.SetActive(p === MissingBlock.TutorialGuide.Phase.Look);
                }
                if (UnityEngine.Object.op_Implicit(this.lookDim)) {
                    this.lookDim.gameObject.SetActive(p === MissingBlock.TutorialGuide.Phase.Look);
                    var c = this.lookDim.color.$clone();
                    c.a = this.lookDimAlpha;
                    this.lookDim.color = c.$clone();
                }
                this.text.text = p === MissingBlock.TutorialGuide.Phase.Look ? "Drag to look around" : p === MissingBlock.TutorialGuide.Phase.Move ? "Drag to move" : p === MissingBlock.TutorialGuide.Phase.Tap ? "Tap to open" : p === MissingBlock.TutorialGuide.Phase.Collect ? "Tap to collect!" : p === MissingBlock.TutorialGuide.Phase.Block ? "Tap the block!" : "";
                this.hiddenAt = -1.0;
            },
            /*MissingBlock.TutorialGuide.Set end.*/

            /*MissingBlock.TutorialGuide.PlaceText start.*/
            /**
             * @instance
             * @private
             * @this MissingBlock.TutorialGuide
             * @memberof MissingBlock.TutorialGuide
             * @param   {number}    p
             * @return  {void}
             */
            PlaceText: function (p) {
                var $t;
                if (!this.textSaved) {
                    this.textAnchorMin = this.textRect.anchorMin.$clone();
                    this.textAnchorMax = this.textRect.anchorMax.$clone();
                    this.textPos = this.textRect.anchoredPosition.$clone();
                    this.textSaved = true;
                }
                if (p === MissingBlock.TutorialGuide.Phase.Tap) {
                    // above the chest so it doesn't collide with "Drag to move" over the joystick
                    this.textRect.anchorMin = ($t = new pc.Vec2( 0.5, this.tapTextY ), this.textRect.anchorMax = $t.$clone(), $t);
                    this.textRect.anchoredPosition = pc.Vec2.ZERO.clone();
                } else {
                    this.textRect.anchorMin = this.textAnchorMin.$clone();
                    this.textRect.anchorMax = this.textAnchorMax.$clone();
                    this.textRect.anchoredPosition = this.textPos.$clone();
                }
            },
            /*MissingBlock.TutorialGuide.PlaceText end.*/

            /*MissingBlock.TutorialGuide.HideTemporarily start.*/
            /**
             * @instance
             * @public
             * @this MissingBlock.TutorialGuide
             * @memberof MissingBlock.TutorialGuide
             * @return  {void}
             */
            HideTemporarily: function () {
                if (this.Current === MissingBlock.TutorialGuide.Phase.None) {
                    return;
                }
                this.pending = this.Current;
                this.Set(MissingBlock.TutorialGuide.Phase.None);
                this.hiddenAt = UnityEngine.Time.time;
            },
            /*MissingBlock.TutorialGuide.HideTemporarily end.*/

            /*MissingBlock.TutorialGuide.SetBlockTarget start.*/
            SetBlockTarget: function (r) {
                this.blockRect = r;
            },
            /*MissingBlock.TutorialGuide.SetBlockTarget end.*/

            /*MissingBlock.TutorialGuide.Update start.*/
            Update: function () {
                this.t += UnityEngine.Time.deltaTime;
                if (this.hiddenAt >= 0 && UnityEngine.Time.time - this.hiddenAt > this.idleReshow) {
                    this.hiddenAt = -1.0;
                    this.Set(this.pending);
                }

                if (UnityEngine.Object.op_Implicit(this.arrow) && this.arrow.gameObject.activeSelf && UnityEngine.Object.op_Implicit(this.TargetChest)) {
                    var sp = this.cam.WorldToScreenPoint(this.TargetChest.position.$clone().add( pc.Vec3.UP.clone().clone().scale( (this.arrowHeight + Math.sin(UnityEngine.Time.time * 4.0) * 0.12) ) ));
                    var visible = sp.z > 0.0;
                    this.arrow.localScale = visible ? new pc.Vec3( 1, 1, 1 ) : pc.Vec3.ZERO.clone();
                    if (visible) {
                        this.arrow.position = new pc.Vec3( Math.max(UnityEngine.Screen.width * 0.08, Math.min(sp.x, UnityEngine.Screen.width * 0.92)), Math.max(UnityEngine.Screen.height * 0.32, Math.min(sp.y, UnityEngine.Screen.height * 0.85)), 0.0 );
                    }
                }

                if (this.MoveHint && UnityEngine.MonoBehaviour.op_Inequality(this.joystick, null)) {
                    var a = UnityEngine.Time.time * 3.2 + 1.57079637;
                    this.joystick.ShowKnob(new pc.Vec2( Math.cos(a), Math.sin(a) ));
                }

                switch (this.Current) {
                    case MissingBlock.TutorialGuide.Phase.Look: 
                        {
                            if (UnityEngine.Object.op_Implicit(this.lookPath)) {
                                var a1 = this.t * this.lookSpeed;
                                var r = this.lookPath.rect.$clone();
                                this.hand.position = this.lookPath.TransformPoint$1(new pc.Vec3( r.center.x + r.width * this.lookCurve.x * Math.sin(a1), r.center.y + r.height * this.lookCurve.y * Math.sin(2.0 * a1), 0.0 ));
                            }
                            this.hand.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( this.handScale );
                            break;
                        }
                    case MissingBlock.TutorialGuide.Phase.Tap: 
                    case MissingBlock.TutorialGuide.Phase.Collect: 
                        if (UnityEngine.Object.op_Implicit(this.TargetChest)) {
                            var sp1 = this.cam.WorldToScreenPoint(this.TargetChest.position.$clone().add( pc.Vec3.UP.clone().clone().scale( (this.Current === MissingBlock.TutorialGuide.Phase.Collect ? 0.0 : 0.45) ) ));
                            if (sp1.z > 0) {
                                sp1.x = Math.max(UnityEngine.Screen.width * 0.1, Math.min(sp1.x, UnityEngine.Screen.width * 0.85));
                                sp1.y = Math.max(UnityEngine.Screen.height * 0.3, Math.min(sp1.y, UnityEngine.Screen.height * 0.8)); // keep the hand on screen when the chest is very close
                                this.hand.position = sp1.$clone().add( UnityEngine.Vector3.FromVector2(this.handOffset).clone().scale( this.canvasScale ) );
                            }
                            this.hand.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( this.handScale ).clone().scale( (1.0 - 0.15 * Math.abs(Math.sin(this.t * 5.0))) );
                        }
                        break;
                    case MissingBlock.TutorialGuide.Phase.Block: 
                        if (UnityEngine.Object.op_Implicit(this.blockRect)) {
                            this.hand.position = this.blockRect.position.$clone().add( new pc.Vec3( 55.0, -70.0, 0 ).clone().scale( this.canvasScale ) );
                            this.hand.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( this.handScale ).clone().scale( (1.0 - 0.15 * Math.abs(Math.sin(this.t * 5.0))) );
                        }
                        break;
                }
            },
            /*MissingBlock.TutorialGuide.Update end.*/


        }
    });
    /*MissingBlock.TutorialGuide end.*/

    /*MissingBlock.TutorialGuide+Phase start.*/
    Bridge.define("MissingBlock.TutorialGuide.Phase", {
        $kind: 1006,
        statics: {
            fields: {
                None: 0,
                Move: 1,
                Tap: 2,
                Block: 3,
                Collect: 4,
                Look: 5
            }
        }
    });
    /*MissingBlock.TutorialGuide+Phase end.*/

    /*MissingBlock.Tween start.*/
    /**
     * @static
     * @abstract
     * @public
     * @class MissingBlock.Tween
     */
    Bridge.define("MissingBlock.Tween", {
        statics: {
            methods: {
                /*MissingBlock.Tween.EaseOutBack:static start.*/
                EaseOutBack: function (t) {
                    var c1 = 1.70158, c3 = 2.70158;
                    return 1.0 + c3 * Math.pow(t - 1.0, 3) + c1 * Math.pow(t - 1.0, 2);
                },
                /*MissingBlock.Tween.EaseOutBack:static end.*/

                /*MissingBlock.Tween.EaseOutCubic:static start.*/
                EaseOutCubic: function (t) {
                    return 1.0 - Math.pow(1.0 - t, 3);
                },
                /*MissingBlock.Tween.EaseOutCubic:static end.*/

                /*MissingBlock.Tween.EaseInCubic:static start.*/
                EaseInCubic: function (t) {
                    return t * t * t;
                },
                /*MissingBlock.Tween.EaseInCubic:static end.*/

                /*MissingBlock.Tween.EaseInOutSine:static start.*/
                EaseInOutSine: function (t) {
                    return -(Math.cos(UnityEngine.Mathf.PI * t) - 1.0) / 2.0;
                },
                /*MissingBlock.Tween.EaseInOutSine:static end.*/

                /*MissingBlock.Tween.Run:static start.*/
                Run: function (duration, step, ease, done) {
                    var $step = 0,
                        $jumpFromFinally,
                        $returnValue,
                        t,
                        k,
                        $async_e;

                    var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                        try {
                            for (;;) {
                                switch ($step) {
                                    case 0: {
                                        if (ease === void 0) { ease = null; }
                                            if (done === void 0) { done = null; }
                                            t = 0.0;
                                        $step = 1;
                                        continue;
                                    }
                                    case 1: {
                                        if ( t < duration ) {
                                                $step = 2;
                                                continue;
                                            } 
                                            $step = 4;
                                            continue;
                                    }
                                    case 2: {
                                        t += UnityEngine.Time.deltaTime;
                                            k = Math.max(0, Math.min(1, t / duration));
                                            step(!Bridge.staticEquals(ease, null) ? ease(k) : k);
                                            $enumerator.current = null;
                                            $step = 3;
                                            return true;
                                    }
                                    case 3: {
                                        
                                            $step = 1;
                                            continue;
                                    }
                                    case 4: {
                                        step(1.0);
                                            !Bridge.staticEquals(done, null) ? done() : null;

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
                /*MissingBlock.Tween.Run:static end.*/

                /*MissingBlock.Tween.Delay:static start.*/
                Delay: function (seconds, done) {
                    var $step = 0,
                        $jumpFromFinally,
                        $returnValue,
                        $async_e;

                    var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                        try {
                            for (;;) {
                                switch ($step) {
                                    case 0: {
                                        $enumerator.current = new UnityEngine.WaitForSeconds(seconds);
                                            $step = 1;
                                            return true;
                                    }
                                    case 1: {
                                        !Bridge.staticEquals(done, null) ? done() : null;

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
                /*MissingBlock.Tween.Delay:static end.*/

                /*MissingBlock.Tween.Punch:static start.*/
                /**
                 * @static
                 * @public
                 * @this MissingBlock.Tween
                 * @memberof MissingBlock.Tween
                 * @param   {UnityEngine.Transform}             t           
                 * @param   {number}                            amount      
                 * @param   {number}                            duration
                 * @return  {System.Collections.IEnumerator}
                 */
                Punch: function (t, amount, duration) {
                    var $step = 0,
                        $jumpFromFinally,
                        $returnValue,
                        b,
                        $async_e;

                    var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                        try {
                            for (;;) {
                                switch ($step) {
                                    case 0: {
                                        if (amount === void 0) { amount = 0.25; }
                                            if (duration === void 0) { duration = 0.3; }
                                            b = t.localScale.$clone();
                                            $enumerator.current = MissingBlock.Tween.Run(duration, function (k) {
                                                t.localScale = b.$clone().clone().scale( (1.0 + amount * Math.sin(k * UnityEngine.Mathf.PI) * (1.0 - k)) );
                                            });
                                            $step = 1;
                                            return true;
                                    }
                                    case 1: {
                                        t.localScale = b.$clone();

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
                /*MissingBlock.Tween.Punch:static end.*/


            }
        }
    });
    /*MissingBlock.Tween end.*/

    /*MissingBlock.UIKit start.*/
    /**
     * @static
     * @abstract
     * @public
     * @class MissingBlock.UIKit
     */
    Bridge.define("MissingBlock.UIKit", {
        statics: {
            methods: {
                /*MissingBlock.UIKit.Px:static start.*/
                Px: function (mcPixels) {
                    return mcPixels * MissingBlock.MBAssets.PixelScale;
                },
                /*MissingBlock.UIKit.Px:static end.*/

                /*MissingBlock.UIKit.Rect:static start.*/
                Rect: function (name, parent, size, anchoredPos, anchor, pivot) {
                    var $t, $t1;
                    if (anchor === void 0) { anchor = null; }
                    if (pivot === void 0) { pivot = null; }
                    var go = new UnityEngine.GameObject.$ctor3(name, UnityEngine.RectTransform);
                    var rt = Bridge.cast(go.transform, UnityEngine.RectTransform);
                    rt.SetParent(parent, false);
                    var a = ($t = anchor, $t != null ? $t : new pc.Vec2( 0.5, 0.5 ));
                    rt.anchorMin = (rt.anchorMax = a.$clone(), a.$clone());
                    rt.pivot = ($t1 = pivot, $t1 != null ? $t1 : new pc.Vec2( 0.5, 0.5 ));
                    rt.sizeDelta = size.$clone();
                    rt.anchoredPosition = anchoredPos.$clone();
                    return rt;
                },
                /*MissingBlock.UIKit.Rect:static end.*/

                /*MissingBlock.UIKit.Stretch:static start.*/
                Stretch: function (name, parent) {
                    var $t;
                    var rt = MissingBlock.UIKit.Rect(name, parent, pc.Vec2.ZERO.clone(), pc.Vec2.ZERO.clone());
                    rt.anchorMin = pc.Vec2.ZERO.clone();
                    rt.anchorMax = pc.Vec2.ONE.clone();
                    rt.offsetMin = ($t = pc.Vec2.ZERO.clone(), rt.offsetMax = $t.$clone(), $t);
                    return rt;
                },
                /*MissingBlock.UIKit.Stretch:static end.*/

                /*MissingBlock.UIKit.Image:static start.*/
                Image: function (name, parent, sprite, size, pos, anchor, pivot, sliced, raycast) {
                    if (anchor === void 0) { anchor = null; }
                    if (pivot === void 0) { pivot = null; }
                    if (sliced === void 0) { sliced = false; }
                    if (raycast === void 0) { raycast = false; }
                    var rt = MissingBlock.UIKit.Rect(name, parent, size, pos, System.Nullable.lift1("$clone", anchor), System.Nullable.lift1("$clone", pivot));
                    var img = rt.gameObject.AddComponent(UnityEngine.UI.Image);
                    img.sprite = sprite;
                    img.raycastTarget = raycast;
                    img.type = sliced ? UnityEngine.UI.Image.Type.Sliced : UnityEngine.UI.Image.Type.Simple;
                    img.preserveAspect = !sliced;
                    return img;
                },
                /*MissingBlock.UIKit.Image:static end.*/

                /*MissingBlock.UIKit.Text:static start.*/
                Text: function (name, parent, text, font, size, color, rectSize, pos, align, anchor, pivot) {
                    if (align === void 0) { align = 4; }
                    if (anchor === void 0) { anchor = null; }
                    if (pivot === void 0) { pivot = null; }
                    var rt = MissingBlock.UIKit.Rect(name, parent, rectSize, pos, System.Nullable.lift1("$clone", anchor), System.Nullable.lift1("$clone", pivot));
                    var t = rt.gameObject.AddComponent(UnityEngine.UI.Text);
                    t.font = font;
                    t.fontSize = size;
                    t.color = color.$clone();
                    t.text = text;
                    t.alignment = align;
                    t.horizontalOverflow = UnityEngine.HorizontalWrapMode.Overflow;
                    t.verticalOverflow = UnityEngine.VerticalWrapMode.Overflow;
                    t.raycastTarget = false;
                    t.fontStyle = UnityEngine.FontStyle.Bold;
                    return t;
                },
                /*MissingBlock.UIKit.Text:static end.*/

                /*MissingBlock.UIKit.ShadowText:static start.*/
                /**
                 * @static
                 * @public
                 * @this MissingBlock.UIKit
                 * @memberof MissingBlock.UIKit
                 * @param   {string}                    name        
                 * @param   {UnityEngine.Transform}     parent      
                 * @param   {string}                    text        
                 * @param   {UnityEngine.Font}          font        
                 * @param   {number}                    size        
                 * @param   {UnityEngine.Color}         color       
                 * @param   {UnityEngine.Vector2}       rectSize    
                 * @param   {UnityEngine.Vector2}       pos         
                 * @param   {UnityEngine.TextAnchor}    align       
                 * @param   {?UnityEngine.Vector2}      anchor      
                 * @param   {?UnityEngine.Vector2}      pivot       
                 * @param   {number}                    border
                 * @return  {UnityEngine.UI.Text}
                 */
                ShadowText: function (name, parent, text, font, size, color, rectSize, pos, align, anchor, pivot, border) {
                    var $t;
                    if (align === void 0) { align = 4; }
                    if (anchor === void 0) { anchor = null; }
                    if (pivot === void 0) { pivot = null; }
                    if (border === void 0) { border = 4.0; }
                    var container = MissingBlock.UIKit.Rect(name, parent, rectSize, pos, System.Nullable.lift1("$clone", anchor), System.Nullable.lift1("$clone", pivot));
                    var copies = new (System.Collections.Generic.List$1(UnityEngine.UI.Text)).ctor();
                    var offsets = function (_o1) {
                            _o1.add(new pc.Vec2( border * 1.5, -border * 1.8 ));
                            return _o1;
                        }(new (System.Collections.Generic.List$1(UnityEngine.Vector2)).ctor()); // drop shadow first (furthest back)
                    for (var i = 0; i < 8; i = (i + 1) | 0) {
                        var a = i * UnityEngine.Mathf.PI / 4.0;
                        offsets.add(new pc.Vec2( Math.cos(a), Math.sin(a) ).scale( border ));
                    }
                    for (var i1 = 0; i1 < offsets.Count; i1 = (i1 + 1) | 0) {
                        var c = MissingBlock.UIKit.Text(i1 === 0 ? "Shadow" : "Border" + i1, container, text, font, size, i1 === 0 ? new pc.Color( 0, 0, 0, 0.85 ) : new pc.Color( 0, 0, 0, 1 ), pc.Vec2.ZERO.clone(), offsets.getItem(i1), align);
                        var crt = c.rectTransform;
                        crt.anchorMin = pc.Vec2.ZERO.clone();
                        crt.anchorMax = pc.Vec2.ONE.clone();
                        crt.offsetMin = offsets.getItem(i1).$clone();
                        crt.offsetMax = offsets.getItem(i1).$clone();
                        copies.add(c);
                    }
                    var label = MissingBlock.UIKit.Text("Label", container, text, font, size, color, pc.Vec2.ZERO.clone(), pc.Vec2.ZERO.clone(), align);
                    var lrt = label.rectTransform;
                    lrt.anchorMin = pc.Vec2.ZERO.clone();
                    lrt.anchorMax = pc.Vec2.ONE.clone();
                    lrt.offsetMin = ($t = pc.Vec2.ZERO.clone(), lrt.offsetMax = $t.$clone(), $t);
                    var sync = label.gameObject.AddComponent(MissingBlock.TextBorder);
                    sync.copies = copies.ToArray();
                    return label;
                },
                /*MissingBlock.UIKit.ShadowText:static end.*/

                /*MissingBlock.UIKit.Outline:static start.*/
                Outline: function (g, c, px) {
                    var o = g.gameObject.AddComponent(UnityEngine.UI.Outline);
                    o.effectColor = c.$clone();
                    o.effectDistance = new pc.Vec2( px, -px );
                    return o;
                },
                /*MissingBlock.UIKit.Outline:static end.*/


            }
        }
    });
    /*MissingBlock.UIKit end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","UnityEngine","UnityEngine.UI","System.Collections","MissingBlock","UnityEngine.EventSystems","System.Collections.Generic"];

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*MissingBlock.AdaptiveLayout start.*/
    $m("MissingBlock.AdaptiveLayout", function () { return {"att":1048577,"a":2,"at":[new UnityEngine.ExecuteAlwaysAttribute(),new UnityEngine.RequireComponent.ctor(UnityEngine.UI.CanvasScaler)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Apply","t":8,"sn":"Apply","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"IsLandscape","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsLandscape","t":8,"rt":$n[0].Boolean,"fg":"IsLandscape","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_IsLandscape","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"IsLandscape"},"fn":"IsLandscape"},{"a":2,"n":"cam","t":4,"rt":$n[1].Camera,"sn":"cam"},{"a":2,"n":"landscapeFov","t":4,"rt":$n[0].Single,"sn":"landscapeFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"landscapeReference","t":4,"rt":$n[1].Vector2,"sn":"landscapeReference"},{"a":1,"n":"lastH","t":4,"rt":$n[0].Int32,"sn":"lastH","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastW","t":4,"rt":$n[0].Int32,"sn":"lastW","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"portraitFov","t":4,"rt":$n[0].Single,"sn":"portraitFov","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"portraitReference","t":4,"rt":$n[1].Vector2,"sn":"portraitReference"},{"a":1,"n":"scaler","t":4,"rt":$n[2].CanvasScaler,"sn":"scaler"},{"a":1,"backing":true,"n":"<IsLandscape>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"IsLandscape","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*MissingBlock.AdaptiveLayout end.*/

    /*MissingBlock.Chest start.*/
    $m("MissingBlock.Chest", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Close","t":8,"pi":[{"n":"onClosed","dv":null,"o":true,"pt":Function,"ps":0}],"sn":"Close","rt":$n[0].Void,"p":[Function]},{"a":2,"n":"Open","t":8,"pi":[{"n":"onOpened","dv":null,"o":true,"pt":Function,"ps":0}],"sn":"Open","rt":$n[0].Void,"p":[Function]},{"a":1,"n":"Reset","t":8,"sn":"Reset","rt":$n[0].Void},{"a":2,"n":"ShowEmpty","t":8,"sn":"ShowEmpty","rt":$n[0].Void},{"a":1,"n":"Swing","t":8,"pi":[{"n":"target","pt":$n[0].Single,"ps":0},{"n":"duration","pt":$n[0].Single,"ps":1},{"n":"ease","pt":Function,"ps":2},{"n":"done","pt":Function,"ps":3}],"sn":"Swing","rt":$n[3].IEnumerator,"p":[$n[0].Single,$n[0].Single,Function,Function]},{"a":2,"n":"InteractPoint","t":16,"rt":$n[1].Vector3,"g":{"a":2,"n":"get_InteractPoint","t":8,"rt":$n[1].Vector3,"fg":"InteractPoint"},"fn":"InteractPoint"},{"a":2,"n":"IsOpen","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsOpen","t":8,"rt":$n[0].Boolean,"fg":"IsOpen","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_IsOpen","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"IsOpen"},"fn":"IsOpen"},{"a":2,"n":"WasOpened","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_WasOpened","t":8,"rt":$n[0].Boolean,"fg":"WasOpened","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_WasOpened","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"WasOpened"},"fn":"WasOpened"},{"a":1,"n":"anim","t":4,"rt":$n[1].Coroutine,"sn":"anim"},{"a":2,"n":"closeDuration","t":4,"rt":$n[0].Single,"sn":"closeDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Cobwebs inside the chest, shown when it turns out to be empty.")],"a":2,"n":"emptyDecor","t":4,"rt":$n[1].GameObject,"sn":"emptyDecor"},{"a":2,"n":"lidPivot","t":4,"rt":$n[1].Transform,"sn":"lidPivot"},{"a":2,"n":"openAngle","t":4,"rt":$n[0].Single,"sn":"openAngle","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"openDuration","t":4,"rt":$n[0].Single,"sn":"openDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"backing":true,"n":"<IsOpen>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"IsOpen","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"backing":true,"n":"<WasOpened>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"WasOpened","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*MissingBlock.Chest end.*/

    /*MissingBlock.GameFlow start.*/
    $m("MissingBlock.GameFlow", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"at":[new UnityEngine.ContextMenu.ctor("Build UI in scene")],"a":2,"n":"BuildUI","t":8,"sn":"BuildUI","rt":$n[0].Void},{"a":1,"n":"CloseForTutorial","t":8,"pi":[{"n":"c","pt":$n[4].Chest,"ps":0}],"sn":"CloseForTutorial","rt":$n[0].Boolean,"p":[$n[4].Chest],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"CollectDiamond","t":8,"sn":"CollectDiamond","rt":$n[3].IEnumerator},{"at":[new UnityEngine.ContextMenu.ctor("Debug: open next chest")],"a":2,"n":"DebugOpenNext","t":8,"sn":"DebugOpenNext","rt":$n[0].Void},{"a":1,"n":"EndGame","t":8,"sn":"EndGame","rt":$n[0].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"NearestUnopened","t":8,"sn":"NearestUnopened","rt":$n[4].Chest},{"a":1,"n":"OnChestTapped","t":8,"pi":[{"n":"chest","pt":$n[4].Chest,"ps":0}],"sn":"OnChestTapped","rt":$n[0].Void,"p":[$n[4].Chest]},{"a":1,"n":"OnScreenTap","t":8,"pi":[{"n":"screen","pt":$n[1].Vector2,"ps":0}],"sn":"OnScreenTap","rt":$n[0].Void,"p":[$n[1].Vector2]},{"a":1,"n":"Play","t":8,"pi":[{"n":"clip","pt":$n[1].AudioClip,"ps":0}],"sn":"Play","rt":$n[0].Void,"p":[$n[1].AudioClip]},{"a":1,"n":"SendCTA","t":8,"sn":"SendCTA","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"UpdateTutorialPhase","t":8,"sn":"UpdateTutorialPhase","rt":$n[0].Void},{"a":1,"n":"WaitForCollect","t":8,"sn":"WaitForCollect","rt":$n[0].Void},{"at":[new UnityEngine.HeaderAttribute("Refs")],"a":2,"n":"assets","t":4,"rt":$n[4].MBAssets,"sn":"assets"},{"a":1,"n":"busy","t":4,"rt":$n[0].Boolean,"sn":"busy","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.HeaderAttribute("Scene UI (filled by Build UI in scene \u2014 edit freely afterwards)")],"a":2,"n":"canvas","t":4,"rt":$n[1].Canvas,"sn":"canvas"},{"a":2,"n":"celebrateDelay","t":4,"rt":$n[0].Single,"sn":"celebrateDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"chests","t":4,"rt":System.Array.type(MissingBlock.Chest),"sn":"chests"},{"a":2,"n":"chestsToOpen","t":4,"rt":$n[0].Int32,"sn":"chestsToOpen","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"ctaSent","t":4,"rt":$n[0].Boolean,"sn":"ctaSent","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("How long an empty chest stays open before closing again.")],"a":2,"n":"emptyOpenTime","t":4,"rt":$n[0].Single,"sn":"emptyOpenTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"endButton","t":4,"rt":$n[2].Button,"sn":"endButton"},{"a":2,"n":"endOverlay","t":4,"rt":$n[1].RectTransform,"sn":"endOverlay"},{"a":1,"n":"ended","t":4,"rt":$n[0].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.HeaderAttribute("Effects")],"a":2,"n":"fx","t":4,"rt":$n[4].MBTreasureFX,"sn":"fx"},{"a":2,"n":"hotbar","t":4,"rt":$n[4].Hotbar,"sn":"hotbar"},{"a":2,"n":"input","t":4,"rt":$n[4].MBInput,"sn":"input"},{"a":2,"n":"joystick","t":4,"rt":$n[4].MBJoystick,"sn":"joystick"},{"a":1,"n":"lookedAround","t":4,"rt":$n[0].Boolean,"sn":"lookedAround","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"luna","t":4,"rt":$n[4].LunaController,"sn":"luna"},{"a":1,"n":"opened","t":4,"rt":$n[0].Int32,"sn":"opened","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"player","t":4,"rt":$n[4].PlayerController,"sn":"player"},{"at":[new UnityEngine.HeaderAttribute("Audio")],"a":2,"n":"sfx","t":4,"rt":$n[1].AudioSource,"sn":"sfx"},{"at":[new UnityEngine.HeaderAttribute("Rules"),new UnityEngine.TooltipAttribute("Used only when there is no LunaController in the scene.")],"a":2,"n":"timeLimit","t":4,"rt":$n[0].Single,"sn":"timeLimit","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"topText","t":4,"rt":$n[0].String,"sn":"topText"},{"a":1,"n":"treasureFound","t":4,"rt":$n[0].Boolean,"sn":"treasureFound","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"tutorial","t":4,"rt":$n[4].TutorialGuide,"sn":"tutorial"},{"at":[new UnityEngine.TooltipAttribute("Tutorial shows \"Drag to move\" until the player is this close to the first chest, then \"Tap to open\".")],"a":2,"n":"tutorialTapDistance","t":4,"rt":$n[0].Single,"sn":"tutorialTapDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"waitingCollect","t":4,"rt":$n[0].Boolean,"sn":"waitingCollect","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"walked","t":4,"rt":$n[0].Boolean,"sn":"walked","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*MissingBlock.GameFlow end.*/

    /*MissingBlock.Hotbar start.*/
    $m("MissingBlock.Hotbar", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Build","t":8,"pi":[{"n":"canvas","pt":$n[1].Transform,"ps":0}],"sn":"Build","rt":$n[0].Void,"p":[$n[1].Transform]},{"a":2,"n":"BuildStatus","t":8,"sn":"BuildStatus","rt":$n[0].Void},{"a":2,"n":"FillEmptySlot","t":8,"pi":[{"n":"sprite","pt":$n[1].Sprite,"ps":0}],"sn":"FillEmptySlot","rt":$n[0].Void,"p":[$n[1].Sprite]},{"a":2,"n":"PulseEmptySlot","t":8,"pi":[{"n":"seconds","pt":$n[0].Single,"ps":0}],"sn":"PulseEmptySlot","rt":$n[3].IEnumerator,"p":[$n[0].Single]},{"a":2,"n":"EmptySlotRect","t":16,"rt":$n[1].RectTransform,"g":{"a":2,"n":"get_EmptySlotRect","t":8,"rt":$n[1].RectTransform,"fg":"EmptySlotRect"},"fn":"EmptySlotRect"},{"a":2,"n":"armorPoints","t":4,"rt":$n[0].Int32,"sn":"armorPoints","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"assets","t":4,"rt":$n[4].MBAssets,"sn":"assets"},{"a":2,"n":"bottomMargin","t":4,"rt":$n[0].Single,"sn":"bottomMargin","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"emptySlot","t":4,"rt":$n[0].Int32,"sn":"emptySlot","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"food","t":4,"rt":$n[0].Int32,"sn":"food","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.HeaderAttribute("Survival HUD values")],"a":2,"n":"hearts","t":4,"rt":$n[0].Int32,"sn":"hearts","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"icons","t":4,"rt":System.Array.type(UnityEngine.UI.Image),"sn":"icons"},{"a":2,"n":"level","t":4,"rt":$n[0].Int32,"sn":"level","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"levelText","t":4,"rt":$n[2].Text,"sn":"levelText"},{"at":[new UnityEngine.HeaderAttribute("Scene refs (filled by Build UI)")],"a":2,"n":"root","t":4,"rt":$n[1].RectTransform,"sn":"root"},{"a":2,"n":"selector","t":4,"rt":$n[2].Image,"sn":"selector"},{"a":2,"n":"slots","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"slots"},{"a":2,"n":"statusRoot","t":4,"rt":$n[1].RectTransform,"sn":"statusRoot"},{"at":[new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"xp","t":4,"rt":$n[0].Single,"sn":"xp","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"xpFill","t":4,"rt":$n[2].Image,"sn":"xpFill"}]}; }, $n);
    /*MissingBlock.Hotbar end.*/

    /*MissingBlock.LookArea start.*/
    $m("MissingBlock.LookArea", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"OnBeginDrag","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnBeginDrag","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"OnEndDrag","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnEndDrag","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"OnInitializePotentialDrag","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnInitializePotentialDrag","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"e","pt":$n[5].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[5].PointerEventData]},{"a":2,"n":"input","t":4,"rt":$n[4].MBInput,"sn":"input"}]}; }, $n);
    /*MissingBlock.LookArea end.*/

    /*MissingBlock.LunaController start.*/
    $m("MissingBlock.LunaController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"at":[new UnityEngine.HeaderAttribute("Audio"),new UnityEngine.LunaPlaygroundAssetAttribute("Background music", 1, "Audio")],"a":2,"n":"bgm","t":4,"rt":$n[1].AudioClip,"sn":"bgm"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Music enabled", 2, "Audio", false, null)],"a":2,"n":"musicEnabled","t":4,"rt":$n[0].Boolean,"sn":"musicEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Music volume (0-1)", 3, "Audio", false, null),new UnityEngine.LunaPlaygroundFieldStepAttribute(0.05),new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"musicVolume","t":4,"rt":$n[0].Single,"sn":"musicVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("SFX volume (0-1)", 4, "Audio", false, null),new UnityEngine.LunaPlaygroundFieldStepAttribute(0.05),new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"sfxVolume","t":4,"rt":$n[0].Single,"sn":"sfxVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Game"),new UnityEngine.LunaPlaygroundFieldAttribute("Time limit (seconds)", 0, "Game Settings", false, null),new UnityEngine.LunaPlaygroundFieldStepAttribute(1.0)],"a":2,"n":"timeLimit","t":4,"rt":$n[0].Single,"sn":"timeLimit","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*MissingBlock.LunaController end.*/

    /*MissingBlock.MBAssets start.*/
    $m("MissingBlock.MBAssets", function () { return {"att":1048577,"a":2,"at":[Bridge.apply(new UnityEngine.CreateAssetMenuAttribute(), {
        menuName: "MissingBlock/Assets"
    } )],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"PixelScale","is":true,"t":4,"rt":$n[0].Single,"sn":"PixelScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Survival HUD")],"a":2,"n":"armor","t":4,"rt":$n[1].Sprite,"sn":"armor"},{"at":[new UnityEngine.HeaderAttribute("Survival HUD")],"a":2,"n":"armorEmpty","t":4,"rt":$n[1].Sprite,"sn":"armorEmpty"},{"a":2,"n":"arrow","t":4,"rt":$n[1].Sprite,"sn":"arrow"},{"a":2,"n":"chestClose","t":4,"rt":$n[1].AudioClip,"sn":"chestClose"},{"a":2,"n":"chestOpen","t":4,"rt":$n[1].AudioClip,"sn":"chestOpen"},{"a":2,"n":"close","t":4,"rt":$n[1].Sprite,"sn":"close"},{"a":2,"n":"crosshair","t":4,"rt":$n[1].Sprite,"sn":"crosshair"},{"a":2,"n":"font","t":4,"rt":$n[1].Font,"sn":"font"},{"at":[new UnityEngine.HeaderAttribute("Survival HUD")],"a":2,"n":"food","t":4,"rt":$n[1].Sprite,"sn":"food"},{"a":2,"n":"hand","t":4,"rt":$n[1].Sprite,"sn":"hand"},{"at":[new UnityEngine.HeaderAttribute("Survival HUD")],"a":2,"n":"heart","t":4,"rt":$n[1].Sprite,"sn":"heart"},{"at":[new UnityEngine.HeaderAttribute("Survival HUD")],"a":2,"n":"heartEmpty","t":4,"rt":$n[1].Sprite,"sn":"heartEmpty"},{"a":2,"n":"hotbar","t":4,"rt":$n[1].Sprite,"sn":"hotbar"},{"a":2,"n":"hotbarItems","t":4,"rt":System.Array.type(UnityEngine.Sprite),"sn":"hotbarItems"},{"a":2,"n":"joystickFrame","t":4,"rt":$n[1].Sprite,"sn":"joystickFrame"},{"a":2,"n":"joystickHandle","t":4,"rt":$n[1].Sprite,"sn":"joystickHandle"},{"at":[new UnityEngine.HeaderAttribute("Items")],"a":2,"n":"missingBlockIcon","t":4,"rt":$n[1].Sprite,"sn":"missingBlockIcon"},{"at":[new UnityEngine.HeaderAttribute("Audio")],"a":2,"n":"music","t":4,"rt":$n[1].AudioClip,"sn":"music"},{"at":[new UnityEngine.HeaderAttribute("Minecraft UI")],"a":2,"n":"panel","t":4,"rt":$n[1].Sprite,"sn":"panel"},{"a":2,"n":"pop","t":4,"rt":$n[1].AudioClip,"sn":"pop"},{"a":2,"n":"selector","t":4,"rt":$n[1].Sprite,"sn":"selector"},{"a":2,"n":"slot","t":4,"rt":$n[1].Sprite,"sn":"slot"},{"a":2,"n":"step","t":4,"rt":$n[1].AudioClip,"sn":"step"},{"a":2,"n":"xpBackground","t":4,"rt":$n[1].Sprite,"sn":"xpBackground"},{"a":2,"n":"xpFill","t":4,"rt":$n[1].Sprite,"sn":"xpFill"}]}; }, $n);
    /*MissingBlock.MBAssets end.*/

    /*MissingBlock.MBInput start.*/
    $m("MissingBlock.MBInput", function () { return {"att":1048577,"a":2,"at":[new UnityEngine.DefaultExecutionOrder(-100)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"ConsumeLookDelta","t":8,"sn":"ConsumeLookDelta","rt":$n[1].Vector2},{"a":1,"n":"Down","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"Down","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":1,"n":"Drop","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0}],"sn":"Drop","rt":$n[0].Void,"p":[$n[0].Int32]},{"a":1,"n":"Held","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"Held","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":2,"n":"IgnoreFor","t":8,"pi":[{"n":"seconds","pt":$n[0].Single,"ps":0}],"sn":"IgnoreFor","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"LookDown","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"LookDown","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":2,"n":"LookDrag","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"LookDrag","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":2,"n":"LookUp","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"LookUp","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":2,"n":"ReleaseAll","t":8,"sn":"ReleaseAll","rt":$n[0].Void},{"a":1,"n":"TouchAlive","is":true,"t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0}],"sn":"TouchAlive","rt":$n[0].Boolean,"p":[$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Up","t":8,"pi":[{"n":"id","pt":$n[0].Int32,"ps":0},{"n":"p","pt":$n[1].Vector2,"ps":1}],"sn":"Up","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].Vector2]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"IsLooking","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsLooking","t":8,"rt":$n[0].Boolean,"fg":"IsLooking","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsLooking"},{"a":2,"n":"PixelScale","is":true,"t":16,"rt":$n[0].Single,"g":{"a":2,"n":"get_PixelScale","t":8,"rt":$n[0].Single,"fg":"PixelScale","is":true,"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"PixelScale"},{"a":1,"n":"TapPx","t":16,"rt":$n[0].Single,"g":{"a":1,"n":"get_TapPx","t":8,"rt":$n[0].Single,"fg":"TapPx","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"TapPx"},{"a":2,"n":"Blocked","t":4,"rt":$n[0].Boolean,"sn":"Blocked","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"ignoreUntil","t":4,"rt":$n[0].Single,"sn":"ignoreUntil","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"joyFinger","t":4,"rt":$n[0].Int32,"sn":"joyFinger","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"joyPending","t":4,"rt":$n[0].Boolean,"sn":"joyPending","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"joystick","t":4,"rt":$n[4].MBJoystick,"sn":"joystick"},{"a":1,"n":"lookDelta","t":4,"rt":$n[1].Vector2,"sn":"lookDelta"},{"a":1,"n":"lookFinger","t":4,"rt":$n[0].Int32,"sn":"lookFinger","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lookLast","t":4,"rt":$n[1].Vector2,"sn":"lookLast"},{"a":1,"n":"lookNoTap","t":4,"rt":$n[0].Boolean,"sn":"lookNoTap","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"lookStart","t":4,"rt":$n[1].Vector2,"sn":"lookStart"},{"a":1,"n":"lookStartTime","t":4,"rt":$n[0].Single,"sn":"lookStartTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"lookedOnce","t":4,"rt":$n[0].Boolean,"sn":"lookedOnce","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"mouseHeld","t":4,"rt":$n[0].Boolean,"sn":"mouseHeld","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.TooltipAttribute("Tap / drag threshold in pixels of a 1080-wide screen (scaled to the real screen).")],"a":2,"n":"tapMaxPixels","t":4,"rt":$n[0].Single,"sn":"tapMaxPixels","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"tapMaxTime","t":4,"rt":$n[0].Single,"sn":"tapMaxTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"touchSeen","t":4,"rt":$n[0].Boolean,"sn":"touchSeen","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"OnFirstLook","t":2,"ad":{"a":2,"n":"add_OnFirstLook","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addOnFirstLook","rt":$n[0].Void,"p":[Function]},"r":{"a":2,"n":"remove_OnFirstLook","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeOnFirstLook","rt":$n[0].Void,"p":[Function]}},{"a":2,"n":"OnTap","t":2,"ad":{"a":2,"n":"add_OnTap","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addOnTap","rt":$n[0].Void,"p":[Function]},"r":{"a":2,"n":"remove_OnTap","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeOnTap","rt":$n[0].Void,"p":[Function]}}]}; }, $n);
    /*MissingBlock.MBInput end.*/

    /*MissingBlock.MBJoystick start.*/
    $m("MissingBlock.MBJoystick", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Drag","t":8,"pi":[{"n":"screen","pt":$n[1].Vector2,"ps":0}],"sn":"Drag","rt":$n[0].Void,"p":[$n[1].Vector2]},{"a":2,"n":"IsInside","t":8,"pi":[{"n":"screen","pt":$n[1].Vector2,"ps":0}],"sn":"IsInside","rt":$n[0].Boolean,"p":[$n[1].Vector2],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Local","t":8,"pi":[{"n":"screen","pt":$n[1].Vector2,"ps":0}],"sn":"Local","rt":$n[1].Vector2,"p":[$n[1].Vector2]},{"a":2,"n":"Press","t":8,"pi":[{"n":"screen","pt":$n[1].Vector2,"ps":0}],"sn":"Press","rt":$n[0].Void,"p":[$n[1].Vector2]},{"a":2,"n":"Release","t":8,"sn":"Release","rt":$n[0].Void},{"a":2,"n":"ShowKnob","t":8,"pi":[{"n":"normalized","pt":$n[1].Vector2,"ps":0}],"sn":"ShowKnob","rt":$n[0].Void,"p":[$n[1].Vector2]},{"a":1,"n":"Bg","t":16,"rt":$n[1].RectTransform,"g":{"a":1,"n":"get_Bg","t":8,"rt":$n[1].RectTransform,"fg":"Bg"},"fn":"Bg"},{"a":2,"n":"Direction","t":16,"rt":$n[1].Vector2,"g":{"a":2,"n":"get_Direction","t":8,"rt":$n[1].Vector2,"fg":"Direction"},"s":{"a":1,"n":"set_Direction","t":8,"p":[$n[1].Vector2],"rt":$n[0].Void,"fs":"Direction"},"fn":"Direction"},{"a":2,"n":"IsHeld","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsHeld","t":8,"rt":$n[0].Boolean,"fg":"IsHeld","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_IsHeld","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"IsHeld"},"fn":"IsHeld"},{"a":1,"n":"Radius","t":16,"rt":$n[0].Single,"g":{"a":1,"n":"get_Radius","t":8,"rt":$n[0].Single,"fg":"Radius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"Radius"},{"a":1,"n":"bg","t":4,"rt":$n[1].RectTransform,"sn":"bg"},{"a":2,"n":"knob","t":4,"rt":$n[1].RectTransform,"sn":"knob"},{"at":[new UnityEngine.TooltipAttribute("How far the knob can travel, as a fraction of the background radius.")],"a":2,"n":"knobRange","t":4,"rt":$n[0].Single,"sn":"knobRange","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Touch area as a fraction of the background radius (1 = edge of the circle).")],"a":2,"n":"touchArea","t":4,"rt":$n[0].Single,"sn":"touchArea","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"backing":true,"n":"<Direction>k__BackingField","t":4,"rt":$n[1].Vector2,"sn":"Direction"},{"a":1,"backing":true,"n":"<IsHeld>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"IsHeld","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*MissingBlock.MBJoystick end.*/

    /*MissingBlock.MBTreasureFX start.*/
    $m("MissingBlock.MBTreasureFX", function () { return {"nested":[$n[4].MBTreasureFX.P],"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"Firework","t":8,"pi":[{"n":"from","pt":$n[1].Vector3,"ps":0}],"sn":"Firework","rt":$n[3].IEnumerator,"p":[$n[1].Vector3]},{"a":2,"n":"FlyDiamondTo","t":8,"pi":[{"n":"screenPos","pt":$n[1].Vector2,"ps":0},{"n":"duration","pt":$n[0].Single,"ps":1}],"sn":"FlyDiamondTo","rt":$n[3].IEnumerator,"p":[$n[1].Vector2,$n[0].Single]},{"a":1,"n":"Get","t":8,"pi":[{"n":"tile","pt":$n[0].Int32,"ps":0}],"sn":"Get","rt":$n[1].GameObject,"p":[$n[0].Int32]},{"a":2,"n":"PlayEmpty","t":8,"pi":[{"n":"chestTop","pt":$n[1].Vector3,"ps":0}],"sn":"PlayEmpty","rt":$n[0].Void,"p":[$n[1].Vector3]},{"a":2,"n":"PlayTreasure","t":8,"pi":[{"n":"chestTop","pt":$n[1].Vector3,"ps":0},{"n":"onShown","pt":Function,"ps":1}],"sn":"PlayTreasure","rt":$n[0].Void,"p":[$n[1].Vector3,Function]},{"a":1,"n":"Put","t":8,"pi":[{"n":"tile","pt":$n[0].Int32,"ps":0},{"n":"go","pt":$n[1].GameObject,"ps":1}],"sn":"Put","rt":$n[0].Void,"p":[$n[0].Int32,$n[1].GameObject]},{"a":1,"n":"SparkFountain","t":8,"pi":[{"n":"at","pt":$n[1].Vector3,"ps":0}],"sn":"SparkFountain","rt":$n[0].Void,"p":[$n[1].Vector3]},{"a":1,"n":"Spawn","t":8,"pi":[{"n":"tile","pt":$n[0].Int32,"ps":0},{"n":"pos","pt":$n[1].Vector3,"ps":1},{"n":"vel","pt":$n[1].Vector3,"ps":2},{"n":"life","pt":$n[0].Single,"ps":3},{"n":"s0","pt":$n[0].Single,"ps":4},{"n":"s1","pt":$n[0].Single,"ps":5},{"n":"grav","pt":$n[0].Single,"ps":6},{"n":"spin","dv":0.0,"o":true,"pt":$n[0].Single,"ps":7},{"n":"billboard","dv":true,"o":true,"pt":$n[0].Boolean,"ps":8}],"sn":"Spawn","rt":$n[4].MBTreasureFX.P,"p":[$n[0].Int32,$n[1].Vector3,$n[1].Vector3,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Single,$n[0].Boolean]},{"a":1,"n":"TreasureRoutine","t":8,"pi":[{"n":"chestTop","pt":$n[1].Vector3,"ps":0},{"n":"onShown","pt":Function,"ps":1}],"sn":"TreasureRoutine","rt":$n[3].IEnumerator,"p":[$n[1].Vector3,Function]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"Cobweb","is":true,"t":4,"rt":$n[0].Int32,"sn":"Cobweb","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"ConfettiBlue","is":true,"t":4,"rt":$n[0].Int32,"sn":"ConfettiBlue","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"ConfettiGreen","is":true,"t":4,"rt":$n[0].Int32,"sn":"ConfettiGreen","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"ConfettiRed","is":true,"t":4,"rt":$n[0].Int32,"sn":"ConfettiRed","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"ConfettiYellow","is":true,"t":4,"rt":$n[0].Int32,"sn":"ConfettiYellow","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotCyan","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotCyan","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotGreen","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotGreen","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotPink","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotPink","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotRed","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotRed","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotWhite","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotWhite","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"DotYellow","is":true,"t":4,"rt":$n[0].Int32,"sn":"DotYellow","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Dust","is":true,"t":4,"rt":$n[0].Int32,"sn":"Dust","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Glow","is":true,"t":4,"rt":$n[0].Int32,"sn":"Glow","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Rays","is":true,"t":4,"rt":$n[0].Int32,"sn":"Rays","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Shard","is":true,"t":4,"rt":$n[0].Int32,"sn":"Shard","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Star","is":true,"t":4,"rt":$n[0].Int32,"sn":"Star","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"additive","t":4,"rt":$n[1].Material,"sn":"additive"},{"a":2,"n":"alpha","t":4,"rt":$n[1].Material,"sn":"alpha"},{"a":2,"n":"burstSparks","t":4,"rt":$n[0].Int32,"sn":"burstSparks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.HeaderAttribute("Refs (filled by the editor setup)")],"a":2,"n":"cam","t":4,"rt":$n[1].Camera,"sn":"cam"},{"a":2,"n":"diamond","t":4,"rt":$n[1].Transform,"sn":"diamond"},{"a":1,"n":"diamondBase","t":4,"rt":$n[1].Vector3,"sn":"diamondBase"},{"a":2,"n":"diamondSize","t":4,"rt":$n[0].Single,"sn":"diamondSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"fireworkInterval","t":4,"rt":$n[0].Single,"sn":"fireworkInterval","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Fireworks launched from the chest while the diamond is shown.")],"a":2,"n":"fireworks","t":4,"rt":$n[0].Int32,"sn":"fireworks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"glow","t":4,"rt":$n[1].Transform,"sn":"glow"},{"a":1,"n":"parts","t":4,"rt":$n[6].List$1(MissingBlock.MBTreasureFX.P),"sn":"parts","ro":true},{"a":1,"n":"pool","t":4,"rt":System.Array.type(System.Collections.Generic.Stack$1(UnityEngine.GameObject)),"sn":"pool","ro":true},{"a":2,"n":"quads","t":4,"rt":System.Array.type(UnityEngine.Mesh),"sn":"quads"},{"a":1,"n":"rays","t":4,"rt":$n[1].Transform,"sn":"rays"},{"at":[new UnityEngine.HeaderAttribute("Treasure")],"a":2,"n":"riseHeight","t":4,"rt":$n[0].Single,"sn":"riseHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"riseTime","t":4,"rt":$n[0].Single,"sn":"riseTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"showTime","t":4,"rt":$n[0].Single,"sn":"showTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"spinSpeed","t":4,"rt":$n[0].Single,"sn":"spinSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"treasureOn","t":4,"rt":$n[0].Boolean,"sn":"treasureOn","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"treasureT","t":4,"rt":$n[0].Single,"sn":"treasureT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*MissingBlock.MBTreasureFX end.*/

    /*MissingBlock.MBTreasureFX+P start.*/
    $m("MissingBlock.MBTreasureFX.P", function () { return {"td":$n[4].MBTreasureFX,"att":1048579,"a":1,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"age","t":4,"rt":$n[0].Single,"sn":"age","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"billboard","t":4,"rt":$n[0].Boolean,"sn":"billboard","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"grav","t":4,"rt":$n[0].Single,"sn":"grav","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"life","t":4,"rt":$n[0].Single,"sn":"life","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"s0","t":4,"rt":$n[0].Single,"sn":"s0","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"s1","t":4,"rt":$n[0].Single,"sn":"s1","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"spin","t":4,"rt":$n[0].Single,"sn":"spin","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"t","t":4,"rt":$n[1].Transform,"sn":"t"},{"a":2,"n":"v","t":4,"rt":$n[1].Vector3,"sn":"v"}]}; }, $n);
    /*MissingBlock.MBTreasureFX+P end.*/

    /*MissingBlock.PlayerController start.*/
    $m("MissingBlock.PlayerController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"ChestUnderCrosshair","t":8,"sn":"ChestUnderCrosshair","rt":$n[4].Chest},{"a":1,"n":"GroundY","t":8,"pi":[{"n":"pos","pt":$n[1].Vector3,"ps":0}],"sn":"GroundY","rt":$n[0].Single,"p":[$n[1].Vector3],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"InRange","t":8,"pi":[{"n":"c","pt":$n[4].Chest,"ps":0}],"sn":"InRange","rt":$n[0].Boolean,"p":[$n[4].Chest],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"LookAt","t":8,"pi":[{"n":"world","pt":$n[1].Vector3,"ps":0},{"n":"duration","dv":0.3,"o":true,"pt":$n[0].Single,"ps":1}],"sn":"LookAt","rt":$n[0].Void,"p":[$n[1].Vector3,$n[0].Single]},{"a":1,"n":"OnLookTap","t":8,"pi":[{"n":"screenPos","pt":$n[1].Vector2,"ps":0}],"sn":"OnLookTap","rt":$n[0].Void,"p":[$n[1].Vector2]},{"a":1,"n":"PickChest","t":8,"pi":[{"n":"tap","pt":$n[1].Vector2,"ps":0}],"sn":"PickChest","rt":$n[4].Chest,"p":[$n[1].Vector2]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":2,"n":"SwingArm","t":8,"sn":"SwingArm","rt":$n[0].Void},{"a":1,"n":"SwingRoutine","t":8,"sn":"SwingRoutine","rt":$n[3].IEnumerator},{"a":1,"n":"TryMove","t":8,"pi":[{"n":"pos","pt":$n[1].Vector3,"ps":0},{"n":"delta","pt":$n[1].Vector3,"ps":1}],"sn":"TryMove","rt":$n[1].Vector3,"p":[$n[1].Vector3,$n[1].Vector3]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"ArmBase","t":16,"rt":$n[1].Vector3,"g":{"a":1,"n":"get_ArmBase","t":8,"rt":$n[1].Vector3,"fg":"ArmBase"},"fn":"ArmBase"},{"a":2,"n":"ControlEnabled","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_ControlEnabled","t":8,"rt":$n[0].Boolean,"fg":"ControlEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":2,"n":"set_ControlEnabled","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"ControlEnabled"},"fn":"ControlEnabled"},{"a":1,"n":"__Property__Initializer__ControlEnabled","t":4,"rt":$n[0].Boolean,"sn":"__Property__Initializer__ControlEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.TooltipAttribute("Aim tolerance around a chest, as a fraction of the short screen side.")],"a":2,"n":"aimRadius","t":4,"rt":$n[0].Single,"sn":"aimRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"armAnim","t":4,"rt":$n[1].Coroutine,"sn":"armAnim"},{"a":1,"n":"armBase","t":4,"rt":$n[1].Vector3,"sn":"armBase"},{"a":1,"n":"armBaseRot","t":4,"rt":$n[1].Quaternion,"sn":"armBaseRot"},{"a":2,"n":"armPivot","t":4,"rt":$n[1].Transform,"sn":"armPivot"},{"at":[new UnityEngine.HeaderAttribute("Feel")],"a":2,"n":"bobAmount","t":4,"rt":$n[0].Single,"sn":"bobAmount","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Feel")],"a":2,"n":"bobSpeed","t":4,"rt":$n[0].Single,"sn":"bobSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"bobT","t":4,"rt":$n[0].Single,"sn":"bobT","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"bodyRadius","t":4,"rt":$n[0].Single,"sn":"bodyRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"boundsMax","t":4,"rt":$n[1].Vector2,"sn":"boundsMax"},{"a":2,"n":"boundsMin","t":4,"rt":$n[1].Vector2,"sn":"boundsMin"},{"at":[new UnityEngine.HeaderAttribute("Refs")],"a":2,"n":"cam","t":4,"rt":$n[1].Camera,"sn":"cam"},{"a":1,"n":"camBase","t":4,"rt":$n[1].Vector3,"sn":"camBase"},{"a":2,"n":"chests","t":4,"rt":System.Array.type(MissingBlock.Chest),"sn":"chests"},{"a":1,"n":"groundY","t":4,"rt":$n[0].Single,"sn":"groundY","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"input","t":4,"rt":$n[4].MBInput,"sn":"input"},{"a":2,"n":"interactRange","t":4,"rt":$n[0].Single,"sn":"interactRange","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"joystick","t":4,"rt":$n[4].MBJoystick,"sn":"joystick"},{"at":[new UnityEngine.TooltipAttribute("Extra arm offset used in landscape (narrower vertical FOV hides the arm otherwise).")],"a":2,"n":"landscapeArmOffset","t":4,"rt":$n[1].Vector3,"sn":"landscapeArmOffset"},{"at":[new UnityEngine.HeaderAttribute("Look"),new UnityEngine.TooltipAttribute("Degrees per pixel of a 1080-wide screen (scaled to the real screen size, so Luna/CSS pixels feel the same).")],"a":2,"n":"lookSensitivity","t":4,"rt":$n[0].Single,"sn":"lookSensitivity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"lookSmoothing","t":4,"rt":$n[0].Single,"sn":"lookSmoothing","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"maxPitch","t":4,"rt":$n[0].Single,"sn":"maxPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"minPitch","t":4,"rt":$n[0].Single,"sn":"minPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Move")],"a":2,"n":"moveSpeed","t":4,"rt":$n[0].Single,"sn":"moveSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"movedOnce","t":4,"rt":$n[0].Boolean,"sn":"movedOnce","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"pitch","t":4,"rt":$n[0].Single,"sn":"pitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"stepHeight","t":4,"rt":$n[0].Single,"sn":"stepHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"targetPitch","t":4,"rt":$n[0].Single,"sn":"targetPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"targetYaw","t":4,"rt":$n[0].Single,"sn":"targetYaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"yaw","t":4,"rt":$n[0].Single,"sn":"yaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"OnChestTapped","t":2,"ad":{"a":2,"n":"add_OnChestTapped","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addOnChestTapped","rt":$n[0].Void,"p":[Function]},"r":{"a":2,"n":"remove_OnChestTapped","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeOnChestTapped","rt":$n[0].Void,"p":[Function]}},{"a":2,"n":"OnMoved","t":2,"ad":{"a":2,"n":"add_OnMoved","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addOnMoved","rt":$n[0].Void,"p":[Function]},"r":{"a":2,"n":"remove_OnMoved","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeOnMoved","rt":$n[0].Void,"p":[Function]}},{"a":1,"backing":true,"n":"<ControlEnabled>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"ControlEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*MissingBlock.PlayerController end.*/

    /*MissingBlock.TextBorder start.*/
    $m("MissingBlock.TextBorder", function () { return {"att":1048577,"a":2,"at":[new UnityEngine.ExecuteAlwaysAttribute(),new UnityEngine.RequireComponent.ctor(UnityEngine.UI.Text)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"Sync","t":8,"pi":[{"n":"force","pt":$n[0].Boolean,"ps":0}],"sn":"Sync","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":2,"n":"copies","t":4,"rt":System.Array.type(UnityEngine.UI.Text),"sn":"copies"},{"a":1,"n":"label","t":4,"rt":$n[2].Text,"sn":"label"},{"a":1,"n":"lastFont","t":4,"rt":$n[1].Font,"sn":"lastFont"},{"a":1,"n":"lastSize","t":4,"rt":$n[0].Int32,"sn":"lastSize","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastText","t":4,"rt":$n[0].String,"sn":"lastText"}]}; }, $n);
    /*MissingBlock.TextBorder end.*/

    /*MissingBlock.TutorialGuide start.*/
    $m("MissingBlock.TutorialGuide", function () { return {"nested":[$n[4].TutorialGuide.Phase],"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"Build","t":8,"pi":[{"n":"canvas","pt":$n[1].Transform,"ps":0}],"sn":"Build","rt":$n[0].Void,"p":[$n[1].Transform]},{"a":2,"n":"BuildLookDim","t":8,"pi":[{"n":"canvas","pt":$n[1].Transform,"ps":0}],"sn":"BuildLookDim","rt":$n[0].Void,"p":[$n[1].Transform]},{"a":2,"n":"BuildLookPath","t":8,"pi":[{"n":"canvas","pt":$n[1].Transform,"ps":0}],"sn":"BuildLookPath","rt":$n[0].Void,"p":[$n[1].Transform]},{"a":2,"n":"BuildMoveText","t":8,"pi":[{"n":"canvas","pt":$n[1].Transform,"ps":0}],"sn":"BuildMoveText","rt":$n[0].Void,"p":[$n[1].Transform]},{"a":2,"n":"HideTemporarily","t":8,"sn":"HideTemporarily","rt":$n[0].Void},{"a":1,"n":"PlaceText","t":8,"pi":[{"n":"p","pt":$n[4].TutorialGuide.Phase,"ps":0}],"sn":"PlaceText","rt":$n[0].Void,"p":[$n[4].TutorialGuide.Phase]},{"a":2,"n":"Set","t":8,"pi":[{"n":"p","pt":$n[4].TutorialGuide.Phase,"ps":0}],"sn":"Set","rt":$n[0].Void,"p":[$n[4].TutorialGuide.Phase]},{"a":2,"n":"SetBlockTarget","t":8,"pi":[{"n":"r","pt":$n[1].RectTransform,"ps":0}],"sn":"SetBlockTarget","rt":$n[0].Void,"p":[$n[1].RectTransform]},{"a":2,"n":"SetMoveHint","t":8,"pi":[{"n":"on","pt":$n[0].Boolean,"ps":0}],"sn":"SetMoveHint","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"Current","t":16,"rt":$n[4].TutorialGuide.Phase,"g":{"a":2,"n":"get_Current","t":8,"rt":$n[4].TutorialGuide.Phase,"fg":"Current","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},"s":{"a":1,"n":"set_Current","t":8,"p":[$n[4].TutorialGuide.Phase],"rt":$n[0].Void,"fs":"Current"},"fn":"Current"},{"a":2,"n":"MoveHint","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_MoveHint","t":8,"rt":$n[0].Boolean,"fg":"MoveHint","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_MoveHint","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"MoveHint"},"fn":"MoveHint"},{"a":2,"n":"TargetChest","t":16,"rt":$n[1].Transform,"g":{"a":2,"n":"get_TargetChest","t":8,"rt":$n[1].Transform,"fg":"TargetChest"},"s":{"a":2,"n":"set_TargetChest","t":8,"p":[$n[1].Transform],"rt":$n[0].Void,"fs":"TargetChest"},"fn":"TargetChest"},{"a":1,"n":"canvasScale","t":16,"rt":$n[0].Single,"g":{"a":1,"n":"get_canvasScale","t":8,"rt":$n[0].Single,"fg":"canvasScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"canvasScale"},{"a":2,"n":"arrow","t":4,"rt":$n[1].RectTransform,"sn":"arrow"},{"a":2,"n":"arrowHeight","t":4,"rt":$n[0].Single,"sn":"arrowHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"assets","t":4,"rt":$n[4].MBAssets,"sn":"assets"},{"a":1,"n":"blockRect","t":4,"rt":$n[1].RectTransform,"sn":"blockRect"},{"a":2,"n":"cam","t":4,"rt":$n[1].Camera,"sn":"cam"},{"at":[new UnityEngine.HeaderAttribute("Scene refs (filled by Build UI)")],"a":2,"n":"hand","t":4,"rt":$n[1].RectTransform,"sn":"hand"},{"a":2,"n":"handOffset","t":4,"rt":$n[1].Vector2,"sn":"handOffset"},{"at":[new UnityEngine.TooltipAttribute("Size of the tutorial hand (1 = sprite rect size).")],"a":2,"n":"handScale","t":4,"rt":$n[0].Single,"sn":"handScale","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"handleOrbitRadius","t":4,"rt":$n[0].Single,"sn":"handleOrbitRadius","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"hiddenAt","t":4,"rt":$n[0].Single,"sn":"hiddenAt","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"idleReshow","t":4,"rt":$n[0].Single,"sn":"idleReshow","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"joystick","t":4,"rt":$n[4].MBJoystick,"sn":"joystick"},{"at":[new UnityEngine.TooltipAttribute("Half width / half height of the traced curve, as a fraction of the LookPath rect (matches the drawn line).")],"a":2,"n":"lookCurve","t":4,"rt":$n[1].Vector2,"sn":"lookCurve"},{"at":[new UnityEngine.TooltipAttribute("Dark full-screen overlay shown behind the figure 8 during the look hint.")],"a":2,"n":"lookDim","t":4,"rt":$n[2].Image,"sn":"lookDim"},{"a":2,"n":"lookDimAlpha","t":4,"rt":$n[0].Single,"sn":"lookDimAlpha","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Look hint (figure 8)"),new UnityEngine.TooltipAttribute("Dashed horizontal figure 8 in the middle of the screen; the hand traces it. Move/scale this object to change the path.")],"a":2,"n":"lookPath","t":4,"rt":$n[1].RectTransform,"sn":"lookPath"},{"a":2,"n":"lookPathSprite","t":4,"rt":$n[1].Sprite,"sn":"lookPathSprite"},{"a":2,"n":"lookSpeed","t":4,"rt":$n[0].Single,"sn":"lookSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("\"Drag to move\" text above the joystick. Shown together with other hints until the player walks.")],"a":2,"n":"moveTextRect","t":4,"rt":$n[1].RectTransform,"sn":"moveTextRect"},{"a":1,"n":"pending","t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"pending","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":1,"n":"t","t":4,"rt":$n[0].Single,"sn":"t","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Screen height fraction of the \"Tap to open\" text.")],"a":2,"n":"tapTextY","t":4,"rt":$n[0].Single,"sn":"tapTextY","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"text","t":4,"rt":$n[2].Text,"sn":"text"},{"at":[new UnityEngine.TooltipAttribute("Gap between the top of the joystick and the \"Drag to move\" text (canvas units).")],"a":2,"n":"textAboveJoystick","t":4,"rt":$n[0].Single,"sn":"textAboveJoystick","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"textAnchorMax","t":4,"rt":$n[1].Vector2,"sn":"textAnchorMax"},{"a":1,"n":"textAnchorMin","t":4,"rt":$n[1].Vector2,"sn":"textAnchorMin"},{"a":1,"n":"textPos","t":4,"rt":$n[1].Vector2,"sn":"textPos"},{"a":2,"n":"textRect","t":4,"rt":$n[1].RectTransform,"sn":"textRect"},{"a":1,"n":"textSaved","t":4,"rt":$n[0].Boolean,"sn":"textSaved","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"backing":true,"n":"<Current>k__BackingField","t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Current","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":1,"backing":true,"n":"<MoveHint>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"MoveHint","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"backing":true,"n":"<TargetChest>k__BackingField","t":4,"rt":$n[1].Transform,"sn":"TargetChest"}]}; }, $n);
    /*MissingBlock.TutorialGuide end.*/

    /*MissingBlock.TutorialGuide+Phase start.*/
    $m("MissingBlock.TutorialGuide.Phase", function () { return {"td":$n[4].TutorialGuide,"att":258,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Block","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Block","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":2,"n":"Collect","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Collect","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":2,"n":"Look","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Look","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":2,"n":"Move","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Move","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":2,"n":"None","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"None","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}},{"a":2,"n":"Tap","is":true,"t":4,"rt":$n[4].TutorialGuide.Phase,"sn":"Tap","box":function ($v) { return Bridge.box($v, MissingBlock.TutorialGuide.Phase, System.Enum.toStringFn(MissingBlock.TutorialGuide.Phase));}}]}; }, $n);
    /*MissingBlock.TutorialGuide+Phase end.*/

    /*MissingBlock.Tween start.*/
    $m("MissingBlock.Tween", function () { return {"att":1048961,"a":2,"s":true,"m":[{"a":2,"n":"Delay","is":true,"t":8,"pi":[{"n":"seconds","pt":$n[0].Single,"ps":0},{"n":"done","pt":Function,"ps":1}],"sn":"Delay","rt":$n[3].IEnumerator,"p":[$n[0].Single,Function]},{"a":2,"n":"EaseInCubic","is":true,"t":8,"pi":[{"n":"t","pt":$n[0].Single,"ps":0}],"sn":"EaseInCubic","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"EaseInOutSine","is":true,"t":8,"pi":[{"n":"t","pt":$n[0].Single,"ps":0}],"sn":"EaseInOutSine","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"EaseOutBack","is":true,"t":8,"pi":[{"n":"t","pt":$n[0].Single,"ps":0}],"sn":"EaseOutBack","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"EaseOutCubic","is":true,"t":8,"pi":[{"n":"t","pt":$n[0].Single,"ps":0}],"sn":"EaseOutCubic","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"Punch","is":true,"t":8,"pi":[{"n":"t","pt":$n[1].Transform,"ps":0},{"n":"amount","dv":0.25,"o":true,"pt":$n[0].Single,"ps":1},{"n":"duration","dv":0.3,"o":true,"pt":$n[0].Single,"ps":2}],"sn":"Punch","rt":$n[3].IEnumerator,"p":[$n[1].Transform,$n[0].Single,$n[0].Single]},{"a":2,"n":"Run","is":true,"t":8,"pi":[{"n":"duration","pt":$n[0].Single,"ps":0},{"n":"step","pt":Function,"ps":1},{"n":"ease","dv":null,"o":true,"pt":Function,"ps":2},{"n":"done","dv":null,"o":true,"pt":Function,"ps":3}],"sn":"Run","rt":$n[3].IEnumerator,"p":[$n[0].Single,Function,Function,Function]}]}; }, $n);
    /*MissingBlock.Tween end.*/

    /*MissingBlock.UIKit start.*/
    $m("MissingBlock.UIKit", function () { return {"att":1048961,"a":2,"s":true,"m":[{"a":2,"n":"Image","is":true,"t":8,"pi":[{"n":"name","pt":$n[0].String,"ps":0},{"n":"parent","pt":$n[1].Transform,"ps":1},{"n":"sprite","pt":$n[1].Sprite,"ps":2},{"n":"size","pt":$n[1].Vector2,"ps":3},{"n":"pos","pt":$n[1].Vector2,"ps":4},{"n":"anchor","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":5},{"n":"pivot","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":6},{"n":"sliced","dv":false,"o":true,"pt":$n[0].Boolean,"ps":7},{"n":"raycast","dv":false,"o":true,"pt":$n[0].Boolean,"ps":8}],"sn":"Image","rt":$n[2].Image,"p":[$n[0].String,$n[1].Transform,$n[1].Sprite,$n[1].Vector2,$n[1].Vector2,$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Boolean,$n[0].Boolean]},{"a":2,"n":"Outline","is":true,"t":8,"pi":[{"n":"g","pt":$n[2].Graphic,"ps":0},{"n":"c","pt":$n[1].Color,"ps":1},{"n":"px","pt":$n[0].Single,"ps":2}],"sn":"Outline","rt":$n[2].Outline,"p":[$n[2].Graphic,$n[1].Color,$n[0].Single]},{"a":2,"n":"Px","is":true,"t":8,"pi":[{"n":"mcPixels","pt":$n[0].Single,"ps":0}],"sn":"Px","rt":$n[0].Single,"p":[$n[0].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"Rect","is":true,"t":8,"pi":[{"n":"name","pt":$n[0].String,"ps":0},{"n":"parent","pt":$n[1].Transform,"ps":1},{"n":"size","pt":$n[1].Vector2,"ps":2},{"n":"anchoredPos","pt":$n[1].Vector2,"ps":3},{"n":"anchor","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":4},{"n":"pivot","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":5}],"sn":"Rect","rt":$n[1].RectTransform,"p":[$n[0].String,$n[1].Transform,$n[1].Vector2,$n[1].Vector2,$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Nullable$1(UnityEngine.Vector2)]},{"a":2,"n":"ShadowText","is":true,"t":8,"pi":[{"n":"name","pt":$n[0].String,"ps":0},{"n":"parent","pt":$n[1].Transform,"ps":1},{"n":"text","pt":$n[0].String,"ps":2},{"n":"font","pt":$n[1].Font,"ps":3},{"n":"size","pt":$n[0].Int32,"ps":4},{"n":"color","pt":$n[1].Color,"ps":5},{"n":"rectSize","pt":$n[1].Vector2,"ps":6},{"n":"pos","pt":$n[1].Vector2,"ps":7},{"n":"align","dv":4,"o":true,"pt":$n[1].TextAnchor,"ps":8},{"n":"anchor","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":9},{"n":"pivot","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":10},{"n":"border","dv":4.0,"o":true,"pt":$n[0].Single,"ps":11}],"sn":"ShadowText","rt":$n[2].Text,"p":[$n[0].String,$n[1].Transform,$n[0].String,$n[1].Font,$n[0].Int32,$n[1].Color,$n[1].Vector2,$n[1].Vector2,$n[1].TextAnchor,$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Single]},{"a":2,"n":"Stretch","is":true,"t":8,"pi":[{"n":"name","pt":$n[0].String,"ps":0},{"n":"parent","pt":$n[1].Transform,"ps":1}],"sn":"Stretch","rt":$n[1].RectTransform,"p":[$n[0].String,$n[1].Transform]},{"a":2,"n":"Text","is":true,"t":8,"pi":[{"n":"name","pt":$n[0].String,"ps":0},{"n":"parent","pt":$n[1].Transform,"ps":1},{"n":"text","pt":$n[0].String,"ps":2},{"n":"font","pt":$n[1].Font,"ps":3},{"n":"size","pt":$n[0].Int32,"ps":4},{"n":"color","pt":$n[1].Color,"ps":5},{"n":"rectSize","pt":$n[1].Vector2,"ps":6},{"n":"pos","pt":$n[1].Vector2,"ps":7},{"n":"align","dv":4,"o":true,"pt":$n[1].TextAnchor,"ps":8},{"n":"anchor","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":9},{"n":"pivot","dv":null,"o":true,"pt":$n[0].Nullable$1(UnityEngine.Vector2),"ps":10}],"sn":"Text","rt":$n[2].Text,"p":[$n[0].String,$n[1].Transform,$n[0].String,$n[1].Font,$n[0].Int32,$n[1].Color,$n[1].Vector2,$n[1].Vector2,$n[1].TextAnchor,$n[0].Nullable$1(UnityEngine.Vector2),$n[0].Nullable$1(UnityEngine.Vector2)]}]}; }, $n);
    /*MissingBlock.UIKit end.*/

    }});
