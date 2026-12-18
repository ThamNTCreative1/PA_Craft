/**
 * @version 1.0.9848.17942
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*BlockCraft.AxisOptions start.*/
    Bridge.define("BlockCraft.AxisOptions", {
        $kind: 6,
        statics: {
            fields: {
                Both: 0,
                Horizontal: 1,
                Vertical: 2
            }
        }
    });
    /*BlockCraft.AxisOptions end.*/

    /*BlockCraft.CrosshairCreator start.*/
    Bridge.define("BlockCraft.CrosshairCreator", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            canvas: null,
            defaultColor: null,
            interactiveColor: null,
            lineWidth: 0,
            crosshairSize: 0,
            raycastDistance: 0,
            crosshair: null,
            verticalImage: null,
            horizontalImage: null
        },
        ctors: {
            init: function () {
                this.defaultColor = new UnityEngine.Color();
                this.interactiveColor = new UnityEngine.Color();
                this.defaultColor = new pc.Color( 1, 1, 1, 1 );
                this.interactiveColor = new pc.Color( 1, 0, 0, 1 );
                this.lineWidth = 2.0;
                this.crosshairSize = 20.0;
                this.raycastDistance = 100.0;
            }
        },
        methods: {
            /*BlockCraft.CrosshairCreator.Start start.*/
            Start: function () {
                if (UnityEngine.Component.op_Equality(this.canvas, null)) {
                    UnityEngine.Debug.LogError$2("Canvas is not assigned!");
                    this.enabled = false;
                    return;
                }
                this.CreateCrosshair();
                this.raycastDistance = BlockCraft.InteractiveObject.detectionRange;
            },
            /*BlockCraft.CrosshairCreator.Start end.*/

            /*BlockCraft.CrosshairCreator.Update start.*/
            Update: function () {
                var cam = UnityEngine.Camera.main;
                if (UnityEngine.Component.op_Equality(cam, null)) {
                    return;
                }
                var hit = { v : new UnityEngine.RaycastHit() };
                var onInteractive = UnityEngine.Physics.Raycast$1(new UnityEngine.Ray.$ctor1(cam.transform.position, cam.transform.forward), hit, this.raycastDistance) && hit.v.collider.CompareTag("Interactive");
                var c = onInteractive ? this.interactiveColor.$clone() : this.defaultColor.$clone();
                this.verticalImage.color = c.$clone();
                this.horizontalImage.color = c.$clone();
            },
            /*BlockCraft.CrosshairCreator.Update end.*/

            /*BlockCraft.CrosshairCreator.CreateCrosshair start.*/
            CreateCrosshair: function () {
                this.crosshair = new UnityEngine.GameObject.$ctor2("Crosshair");
                this.crosshair.transform.SetParent(this.canvas.transform);
                this.crosshair.transform.localPosition = pc.Vec3.ZERO.clone();
                this.verticalImage = this.CreateLine("VerticalLine", new pc.Vec2( this.lineWidth, this.crosshairSize ));
                this.horizontalImage = this.CreateLine("HorizontalLine", new pc.Vec2( this.crosshairSize, this.lineWidth ));
            },
            /*BlockCraft.CrosshairCreator.CreateCrosshair end.*/

            /*BlockCraft.CrosshairCreator.CreateLine start.*/
            CreateLine: function (lineName, size) {
                var $t;
                var line = new UnityEngine.GameObject.$ctor2(lineName);
                line.transform.SetParent(this.crosshair.transform);
                var rt = line.AddComponent(UnityEngine.RectTransform);
                rt.sizeDelta = size.$clone();
                rt.anchorMin = ($t = new pc.Vec2( 0.5, 0.5 ), rt.anchorMax = $t.$clone(), $t);
                rt.anchoredPosition = pc.Vec2.ZERO.clone();
                var image = line.AddComponent(UnityEngine.UI.Image);
                image.color = this.defaultColor.$clone();
                image.raycastTarget = false;
                return image;
            },
            /*BlockCraft.CrosshairCreator.CreateLine end.*/


        }
    });
    /*BlockCraft.CrosshairCreator end.*/

    /*BlockCraft.DisableOnTap start.*/
    Bridge.define("BlockCraft.DisableOnTap", {
        inherits: [UnityEngine.MonoBehaviour],
        methods: {
            /*BlockCraft.DisableOnTap.Update start.*/
            Update: function () {
                if (UnityEngine.Input.GetMouseButtonDown(0)) {
                    this.gameObject.SetActive(false);
                }
            },
            /*BlockCraft.DisableOnTap.Update end.*/


        }
    });
    /*BlockCraft.DisableOnTap end.*/

    /*BlockCraft.Door start.*/
    Bridge.define("BlockCraft.Door", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            objectToShow: null,
            displayTime: 0,
            soundToPlay: null,
            audioSource: null
        },
        ctors: {
            init: function () {
                this.displayTime = 2.0;
            }
        },
        methods: {
            /*BlockCraft.Door.Start start.*/
            Start: function () {
                if (UnityEngine.GameObject.op_Inequality(this.objectToShow, null)) {
                    this.objectToShow.SetActive(false);
                }
                this.audioSource = this.gameObject.AddComponent(UnityEngine.AudioSource);
                this.audioSource.playOnAwake = false;
            },
            /*BlockCraft.Door.Start end.*/

            /*BlockCraft.Door.OnMouseDown start.*/
            OnMouseDown: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.LunaController.Instance, null) && BlockCraft.LunaController.Instance.IsEnded) {
                    return;
                }
                if (UnityEngine.GameObject.op_Inequality(this.objectToShow, null)) {
                    this.StartCoroutine$1(this.ShowObjectTemporarily());
                }
                this.PlaySound();
            },
            /*BlockCraft.Door.OnMouseDown end.*/

            /*BlockCraft.Door.ShowObjectTemporarily start.*/
            ShowObjectTemporarily: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.objectToShow.SetActive(true);
                                        $enumerator.current = new UnityEngine.WaitForSeconds(this.displayTime);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.objectToShow.SetActive(false);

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
            /*BlockCraft.Door.ShowObjectTemporarily end.*/

            /*BlockCraft.Door.PlaySound start.*/
            PlaySound: function () {
                if (this.soundToPlay == null || UnityEngine.Component.op_Equality(this.audioSource, null)) {
                    return;
                }
                this.audioSource.clip = this.soundToPlay;
                this.audioSource.Play();
            },
            /*BlockCraft.Door.PlaySound end.*/


        }
    });
    /*BlockCraft.Door end.*/

    /*BlockCraft.EndcardManagement start.*/
    Bridge.define("BlockCraft.EndcardManagement", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null
            }
        },
        fields: {
            Config: 0,
            endcard: null,
            automaticRedirectTimeWindow: 0,
            autoRedirectEndcard: false,
            configName: null,
            bannerButton: null,
            useBanner: false
        },
        ctors: {
            init: function () {
                this.automaticRedirectTimeWindow = 6.0;
                this.configName = "default";
            }
        },
        methods: {
            /*BlockCraft.EndcardManagement.Awake start.*/
            Awake: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.EndcardManagement.Instance, null) && UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.EndcardManagement.Instance, this)) {
                    UnityEngine.Object.Destroy(BlockCraft.EndcardManagement.Instance);
                }
                BlockCraft.EndcardManagement.Instance = this;
            },
            /*BlockCraft.EndcardManagement.Awake end.*/

            /*BlockCraft.EndcardManagement.Start start.*/
            Start: function () {
                if (UnityEngine.GameObject.op_Inequality(this.bannerButton, null)) {
                    this.bannerButton.SetActive(this.useBanner);
                }
            },
            /*BlockCraft.EndcardManagement.Start end.*/

            /*BlockCraft.EndcardManagement.SendToStore start.*/
            SendToStore: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.LunaController.Instance, null)) {
                    BlockCraft.LunaController.Instance.OpenStore("store button");
                } else {
                    Luna.Unity.Playable.InstallFullGame();
                }
            },
            /*BlockCraft.EndcardManagement.SendToStore end.*/


        }
    });
    /*BlockCraft.EndcardManagement end.*/

    /*BlockCraft.Joystick start.*/
    Bridge.define("BlockCraft.Joystick", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IDragHandler,UnityEngine.EventSystems.IPointerUpHandler],
        statics: {
            methods: {
                /*BlockCraft.Joystick.Snap:static start.*/
                Snap: function (v) {
                    return v > 0.0 ? 1.0 : v < 0.0 ? -1.0 : 0.0;
                },
                /*BlockCraft.Joystick.Snap:static end.*/

                /*BlockCraft.Joystick.EaseOut:static start.*/
                EaseOut: function (t) {
                    return 1.0 - (1.0 - t) * (1.0 - t);
                },
                /*BlockCraft.Joystick.EaseOut:static end.*/


            }
        },
        fields: {
            handleRange: 0,
            deadZone: 0,
            axisOptions: 0,
            snapX: false,
            snapY: false,
            background: null,
            joystickHandle: null,
            handleScaleOnTouch: 0,
            handleScaleOnRelease: 0,
            animationDuration: 0,
            canvas: null,
            input: null,
            moveRoutine: null,
            scaleRoutine: null
        },
        props: {
            Horizontal: {
                get: function () {
                    return this.snapX ? BlockCraft.Joystick.Snap(this.input.x) : this.input.x;
                }
            },
            Vertical: {
                get: function () {
                    return this.snapY ? BlockCraft.Joystick.Snap(this.input.y) : this.input.y;
                }
            }
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnDrag", "UnityEngine$EventSystems$IDragHandler$OnDrag",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
                this.input = new UnityEngine.Vector2();
                this.handleRange = 1.0;
                this.axisOptions = BlockCraft.AxisOptions.Both;
                this.handleScaleOnTouch = 1.2;
                this.handleScaleOnRelease = 1.0;
                this.animationDuration = 0.2;
            }
        },
        methods: {
            /*BlockCraft.Joystick.Start start.*/
            Start: function () {
                this.canvas = this.GetComponentInParent(UnityEngine.Canvas);
                if (UnityEngine.Component.op_Equality(this.canvas, null) || UnityEngine.Component.op_Equality(this.joystickHandle, null) || UnityEngine.Component.op_Equality(this.background, null)) {
                    UnityEngine.Debug.LogError$2("Joystick needs a parent Canvas, a background and a handle.");
                    return;
                }
                var center = new pc.Vec2( 0.5, 0.5 );
                this.background.pivot = center.$clone();
                this.joystickHandle.anchorMin = center.$clone();
                this.joystickHandle.anchorMax = center.$clone();
                this.joystickHandle.pivot = center.$clone();
                this.joystickHandle.anchoredPosition = pc.Vec2.ZERO.clone();
                this.joystickHandle.localScale = new pc.Vec3( 1, 1, 1 );
            },
            /*BlockCraft.Joystick.Start end.*/

            /*BlockCraft.Joystick.OnPointerDown start.*/
            OnPointerDown: function (eventData) {
                this.ScaleTo(this.handleScaleOnTouch);
                this.OnDrag(eventData);
            },
            /*BlockCraft.Joystick.OnPointerDown end.*/

            /*BlockCraft.Joystick.OnDrag start.*/
            OnDrag: function (eventData) {
                var cam = this.canvas.renderMode === UnityEngine.RenderMode.ScreenSpaceCamera ? this.canvas.worldCamera : null;
                var position = UnityEngine.RectTransformUtility.WorldToScreenPoint(cam, this.background.position);
                var radius = this.background.sizeDelta.$clone().scale( 0.5 );
                var delta = eventData.position.$clone().sub( position );
                this.input = new pc.Vec2( delta.x / (radius.x * this.canvas.scaleFactor), delta.y / (radius.y * this.canvas.scaleFactor) );
                if (this.axisOptions === BlockCraft.AxisOptions.Horizontal) {
                    this.input.y = 0.0;
                } else {
                    if (this.axisOptions === BlockCraft.AxisOptions.Vertical) {
                        this.input.x = 0.0;
                    }
                }
                var magnitude = this.input.length();
                if (magnitude <= this.deadZone) {
                    this.input = pc.Vec2.ZERO.clone();
                } else {
                    if (magnitude > 1.0) {
                        this.input = this.input.clone().normalize().$clone();
                    }
                }
                this.MoveTo(new pc.Vec2( this.input.x * radius.x, this.input.y * radius.y ).scale( this.handleRange ), 0.1);
            },
            /*BlockCraft.Joystick.OnDrag end.*/

            /*BlockCraft.Joystick.OnPointerUp start.*/
            OnPointerUp: function (eventData) {
                this.input = pc.Vec2.ZERO.clone();
                this.ScaleTo(this.handleScaleOnRelease);
                this.MoveTo(pc.Vec2.ZERO.clone(), this.animationDuration);
            },
            /*BlockCraft.Joystick.OnPointerUp end.*/

            /*BlockCraft.Joystick.MoveTo start.*/
            MoveTo: function (target, duration) {
                if (this.moveRoutine != null) {
                    this.StopCoroutine$2(this.moveRoutine);
                }
                this.moveRoutine = this.StartCoroutine$1(this.MoveRoutine(target, duration));
            },
            /*BlockCraft.Joystick.MoveTo end.*/

            /*BlockCraft.Joystick.ScaleTo start.*/
            ScaleTo: function (target) {
                if (this.scaleRoutine != null) {
                    this.StopCoroutine$2(this.scaleRoutine);
                }
                this.scaleRoutine = this.StartCoroutine$1(this.ScaleRoutine(new pc.Vec3( target, target, 1.0 ), this.animationDuration));
            },
            /*BlockCraft.Joystick.ScaleTo end.*/

            /*BlockCraft.Joystick.MoveRoutine start.*/
            MoveRoutine: function (target, duration) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    from,
                    t,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    from = this.joystickHandle.anchoredPosition.$clone();
                                        t = 0.0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( t < duration ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 5;
                                    continue;
                                }
                                case 2: {
                                    this.joystickHandle.anchoredPosition = new pc.Vec2().lerp( from, target, BlockCraft.Joystick.EaseOut(t / duration) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    $step = 4;
                                    continue;
                                }
                                case 4: {
                                    t += UnityEngine.Time.deltaTime;
                                    $step = 1;
                                    continue;
                                }
                                case 5: {
                                    this.joystickHandle.anchoredPosition = target.$clone();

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
            /*BlockCraft.Joystick.MoveRoutine end.*/

            /*BlockCraft.Joystick.ScaleRoutine start.*/
            ScaleRoutine: function (target, duration) {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    from,
                    t,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    from = this.joystickHandle.localScale.$clone();
                                        t = 0.0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( t < duration ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 5;
                                    continue;
                                }
                                case 2: {
                                    this.joystickHandle.localScale = new pc.Vec3().lerp( from, target, BlockCraft.Joystick.EaseOut(t / duration) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    $step = 4;
                                    continue;
                                }
                                case 4: {
                                    t += UnityEngine.Time.deltaTime;
                                    $step = 1;
                                    continue;
                                }
                                case 5: {
                                    this.joystickHandle.localScale = target.$clone();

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
            /*BlockCraft.Joystick.ScaleRoutine end.*/


        }
    });
    /*BlockCraft.Joystick end.*/

    /*BlockCraft.GameManager start.*/
    Bridge.define("BlockCraft.GameManager", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            trackedObjects: null,
            victoryObject: null,
            gravity: null,
            victoryTriggered: false
        },
        ctors: {
            init: function () {
                this.gravity = new UnityEngine.Vector3();
                this.trackedObjects = new (System.Collections.Generic.List$1(UnityEngine.GameObject)).ctor();
                this.gravity = new pc.Vec3( 0.0, -19.62, 0.0 );
            }
        },
        methods: {
            /*BlockCraft.GameManager.Awake start.*/
            Awake: function () {
                UnityEngine.Physics.gravity = this.gravity.$clone();
            },
            /*BlockCraft.GameManager.Awake end.*/

            /*BlockCraft.GameManager.Start start.*/
            Start: function () {
                if (UnityEngine.GameObject.op_Inequality(this.victoryObject, null)) {
                    this.victoryObject.SetActive(false);
                }
            },
            /*BlockCraft.GameManager.Start end.*/

            /*BlockCraft.GameManager.Update start.*/
            Update: function () {
                if (!this.victoryTriggered && this.AreAllTrackedObjectsDisabled()) {
                    this.TriggerVictory();
                }
            },
            /*BlockCraft.GameManager.Update end.*/

            /*BlockCraft.GameManager.AreAllTrackedObjectsDisabled start.*/
            AreAllTrackedObjectsDisabled: function () {
                var $t;
                $t = Bridge.getEnumerator(this.trackedObjects);
                try {
                    while ($t.moveNext()) {
                        var obj = $t.Current;
                        if (UnityEngine.GameObject.op_Inequality(obj, null) && obj.activeSelf) {
                            return false;
                        }
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                return true;
            },
            /*BlockCraft.GameManager.AreAllTrackedObjectsDisabled end.*/

            /*BlockCraft.GameManager.TriggerVictory start.*/
            TriggerVictory: function () {
                this.victoryTriggered = true;
                // The original jumped to the store here by itself; now the next tap does it.
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.LunaController.Instance, null)) {
                    BlockCraft.LunaController.Instance.EndGame();
                }
            },
            /*BlockCraft.GameManager.TriggerVictory end.*/


        }
    });
    /*BlockCraft.GameManager end.*/

    /*BlockCraft.InteractiveObject start.*/
    Bridge.define("BlockCraft.InteractiveObject", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                detectionRange: 0
            },
            ctors: {
                init: function () {
                    this.detectionRange = 9.0;
                }
            },
            methods: {
                /*BlockCraft.InteractiveObject.SetAll:static start.*/
                SetAll: function (objects, active) {
                    var $t;
                    $t = Bridge.getEnumerator(objects);
                    try {
                        while ($t.moveNext()) {
                            var obj = $t.Current;
                            if (UnityEngine.GameObject.op_Inequality(obj, null)) {
                                obj.SetActive(active);
                            }
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                },
                /*BlockCraft.InteractiveObject.SetAll:static end.*/


            }
        },
        fields: {
            callSendToStoreOnClick: false,
            endGameOnClick: false,
            objectsToEnableOnProximity: null,
            objectsToEnableOnClick: null,
            objectsTodesbleOnClick: null,
            isPlayerNearby: false,
            player: null
        },
        ctors: {
            init: function () {
                this.objectsToEnableOnProximity = new (System.Collections.Generic.List$1(UnityEngine.GameObject)).ctor();
                this.objectsToEnableOnClick = new (System.Collections.Generic.List$1(UnityEngine.GameObject)).ctor();
                this.objectsTodesbleOnClick = new (System.Collections.Generic.List$1(UnityEngine.GameObject)).ctor();
            }
        },
        methods: {
            /*BlockCraft.InteractiveObject.Start start.*/
            Start: function () {
                this.player = UnityEngine.GameObject.FindGameObjectWithTag("Player");
                if (UnityEngine.GameObject.op_Equality(this.player, null)) {
                    UnityEngine.Debug.LogError$2("[InteractiveObject] No object tagged 'Player' in the scene.");
                }
            },
            /*BlockCraft.InteractiveObject.Start end.*/

            /*BlockCraft.InteractiveObject.Update start.*/
            Update: function () {
                var $t;
                if (UnityEngine.GameObject.op_Equality(this.player, null)) {
                    return;
                }
                var near = this.IsPlayerWithinSquare(this.player.transform.position);
                if (near && !this.isPlayerNearby) {
                    BlockCraft.InteractiveObject.SetAll(this.objectsToEnableOnProximity, true);
                } else {
                    if (!near && this.isPlayerNearby) {
                        $t = Bridge.getEnumerator(this.objectsToEnableOnProximity);
                        try {
                            while ($t.moveNext()) {
                                var obj = $t.Current;
                                if (UnityEngine.GameObject.op_Inequality(obj, null) && UnityEngine.GameObject.op_Inequality(obj, this.gameObject)) {
                                    obj.SetActive(false);
                                }
                            }
                        } finally {
                            if (Bridge.is($t, System.IDisposable)) {
                                $t.System$IDisposable$Dispose();
                            }
                        }
                        BlockCraft.InteractiveObject.SetAll(this.objectsToEnableOnClick, false);
                    }
                }
                this.isPlayerNearby = near;
            },
            /*BlockCraft.InteractiveObject.Update end.*/

            /*BlockCraft.InteractiveObject.OnMouseDown start.*/
            OnMouseDown: function () {
                if (!this.gameObject.activeInHierarchy || !this.isPlayerNearby) {
                    return;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.LunaController.Instance, null) && BlockCraft.LunaController.Instance.IsEnded) {
                    return;
                }
                BlockCraft.SoundManager.Instance.PlaySFX(BlockCraft.SoundManager.Instance.clickSound);
                BlockCraft.InteractiveObject.SetAll(this.objectsToEnableOnClick, true);
                BlockCraft.InteractiveObject.SetAll(this.objectsTodesbleOnClick, false);
                if (this.endGameOnClick && UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.LunaController.Instance, null)) {
                    BlockCraft.LunaController.Instance.EndGame();
                }
                if (this.callSendToStoreOnClick) {
                    BlockCraft.EndcardManagement.Instance.SendToStore();
                }
            },
            /*BlockCraft.InteractiveObject.OnMouseDown end.*/

            /*BlockCraft.InteractiveObject.IsPlayerWithinSquare start.*/
            IsPlayerWithinSquare: function (p) {
                var c = this.transform.position.$clone();
                return Math.abs(p.x - c.x) <= BlockCraft.InteractiveObject.detectionRange && Math.abs(p.z - c.z) <= BlockCraft.InteractiveObject.detectionRange;
            },
            /*BlockCraft.InteractiveObject.IsPlayerWithinSquare end.*/


        }
    });
    /*BlockCraft.InteractiveObject end.*/

    /*BlockCraft.LunaController start.*/
    Bridge.define("BlockCraft.LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                MaxTapMove: 0,
                StoreCooldown: 0,
                Instance: null
            },
            ctors: {
                init: function () {
                    this.MaxTapMove = 0.03;
                    this.StoreCooldown = 0.5;
                }
            }
        },
        fields: {
            clicksToCta: 0,
            repeatClickCta: false,
            box1ItemToCta: false,
            box2ItemToCta: false,
            box3ItemToCta: false,
            timeEnd: 0,
            bgmEnabled: false,
            bgmVolume: 0,
            bgmClip: null,
            bgmSource: null,
            endCtaButton: null,
            logOnlyInEditor: false,
            timer: 0,
            clicks: 0,
            clickCtaDone: false,
            tapValid: false,
            tapStart: null,
            lastStoreTime: 0,
            IsEnded: false,
            StoreOpens: 0
        },
        ctors: {
            init: function () {
                this.tapStart = new UnityEngine.Vector2();
                this.clicksToCta = 10;
                this.repeatClickCta = true;
                this.box1ItemToCta = true;
                this.box2ItemToCta = true;
                this.box3ItemToCta = true;
                this.timeEnd = 30.0;
                this.bgmEnabled = true;
                this.bgmVolume = 1.0;
                this.logOnlyInEditor = true;
                this.lastStoreTime = -10.0;
            }
        },
        methods: {
            /*BlockCraft.LunaController.Awake start.*/
            Awake: function () {
                BlockCraft.LunaController.Instance = this;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.endCtaButton, null)) {
                    this.endCtaButton.gameObject.SetActive(false);
                }
                this.SetupBgm();
            },
            /*BlockCraft.LunaController.Awake end.*/

            /*BlockCraft.LunaController.Start start.*/
            Start: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.endCtaButton, null)) {
                    this.endCtaButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OnEndButton));
                }
            },
            /*BlockCraft.LunaController.Start end.*/

            /*BlockCraft.LunaController.Update start.*/
            Update: function () {
                if (this.IsEnded) {
                    return;
                }
                this.CountClicks();
                if (this.timeEnd <= 0.0) {
                    return;
                }
                this.timer += UnityEngine.Time.deltaTime;
                if (this.timer >= this.timeEnd) {
                    this.EndGame();
                }
            },
            /*BlockCraft.LunaController.Update end.*/

            /*BlockCraft.LunaController.SetupBgm start.*/
            SetupBgm: function () {
                if (UnityEngine.Component.op_Equality(this.bgmSource, null)) {
                    return;
                }
                if (this.bgmClip != null && !Bridge.referenceEquals(this.bgmSource.clip, this.bgmClip)) {
                    this.bgmSource.clip = this.bgmClip;
                    if (this.bgmEnabled && this.bgmSource.gameObject.activeInHierarchy) {
                        this.bgmSource.Play();
                    }
                }
                this.bgmSource.volume = Math.max(0, Math.min(1, this.bgmVolume));
                this.bgmSource.enabled = this.bgmEnabled;
            },
            /*BlockCraft.LunaController.SetupBgm end.*/

            /*BlockCraft.LunaController.CountClicks start.*/
            CountClicks: function () {
                if (this.clicksToCta <= 0 || this.clickCtaDone) {
                    return;
                }
                if (UnityEngine.Input.GetMouseButtonDown(0)) {
                    this.TapDown(UnityEngine.Vector2.FromVector3(UnityEngine.Input.mousePosition));
                } else {
                    if (UnityEngine.Input.GetMouseButtonUp(0)) {
                        this.TapUp(UnityEngine.Vector2.FromVector3(UnityEngine.Input.mousePosition));
                    }
                }
            },
            /*BlockCraft.LunaController.CountClicks end.*/

            /*BlockCraft.LunaController.TapDown start.*/
            TapDown: function (position) {
                this.tapValid = true;
                this.tapStart = position.$clone();
            },
            /*BlockCraft.LunaController.TapDown end.*/

            /*BlockCraft.LunaController.TapUp start.*/
            TapUp: function (position) {
                if (!this.tapValid) {
                    return;
                }
                this.tapValid = false;
                if ((position.$clone().sub( this.tapStart )).length() > UnityEngine.Screen.width * BlockCraft.LunaController.MaxTapMove) {
                    return;
                }
                this.clicks = (this.clicks + 1) | 0;
                if (this.clicks < this.clicksToCta) {
                    return;
                }
                this.clicks = 0;
                this.clickCtaDone = !this.repeatClickCta;
                this.OpenStore("click " + this.clicksToCta);
            },
            /*BlockCraft.LunaController.TapUp end.*/

            /*BlockCraft.LunaController.OnItemChosen start.*/
            OnItemChosen: function (box) {
                var toCta = box === 1 ? this.box1ItemToCta : box === 2 ? this.box2ItemToCta : this.box3ItemToCta;
                if (toCta) {
                    this.OpenStore("item of box " + box);
                }
            },
            /*BlockCraft.LunaController.OnItemChosen end.*/

            /*BlockCraft.LunaController.EndGame start.*/
            EndGame: function () {
                if (this.IsEnded) {
                    return;
                }
                this.IsEnded = true;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.endCtaButton, null)) {
                    this.endCtaButton.gameObject.SetActive(true);
                }
                Luna.Unity.LifeCycle.GameEnded();
            },
            /*BlockCraft.LunaController.EndGame end.*/

            /*BlockCraft.LunaController.OnEndButton start.*/
            OnEndButton: function () {
                this.OpenStore("end button");
            },
            /*BlockCraft.LunaController.OnEndButton end.*/

            /*BlockCraft.LunaController.OpenStore start.*/
            OpenStore: function (reason) {
                if (UnityEngine.Time.unscaledTime - this.lastStoreTime < BlockCraft.LunaController.StoreCooldown) {
                    return;
                }
                this.lastStoreTime = UnityEngine.Time.unscaledTime;
                this.StoreOpens = (this.StoreOpens + 1) | 0;
                Luna.Unity.Playable.InstallFullGame();
            },
            /*BlockCraft.LunaController.OpenStore end.*/


        }
    });
    /*BlockCraft.LunaController end.*/

    /*BlockCraft.OrientationManager start.*/
    Bridge.define("BlockCraft.OrientationManager", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null
            },
            events: {
                OrientationChangeEvent: null
            }
        },
        fields: {
            lastScreenRatio: 0,
            isCurrentlyPortrait: false
        },
        props: {
            IsCurrentlyPortrait: {
                get: function () {
                    this.CheckIfPortrait();
                    return this.isCurrentlyPortrait;
                }
            }
        },
        methods: {
            /*BlockCraft.OrientationManager.Awake start.*/
            Awake: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.OrientationManager.Instance, null) && UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.OrientationManager.Instance, this)) {
                    UnityEngine.Object.Destroy(this);
                } else {
                    BlockCraft.OrientationManager.Instance = this;
                }
            },
            /*BlockCraft.OrientationManager.Awake end.*/

            /*BlockCraft.OrientationManager.Start start.*/
            Start: function () {
                this.StartCoroutine$1(this.InitializeOrientation());
            },
            /*BlockCraft.OrientationManager.Start end.*/

            /*BlockCraft.OrientationManager.InitializeOrientation start.*/
            InitializeOrientation: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    $enumerator.current = null;
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.CheckIfPortrait();
                                        this.Notify();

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
            /*BlockCraft.OrientationManager.InitializeOrientation end.*/

            /*BlockCraft.OrientationManager.Update start.*/
            Update: function () {
                if (this.CheckIfPortrait()) {
                    this.Notify();
                }
            },
            /*BlockCraft.OrientationManager.Update end.*/

            /*BlockCraft.OrientationManager.Notify start.*/
            Notify: function () {
                if (!Bridge.staticEquals(BlockCraft.OrientationManager.OrientationChangeEvent, null)) {
                    BlockCraft.OrientationManager.OrientationChangeEvent(this.isCurrentlyPortrait);
                }
            },
            /*BlockCraft.OrientationManager.Notify end.*/

            /*BlockCraft.OrientationManager.CheckIfPortrait start.*/
            CheckIfPortrait: function () {
                var ratio = UnityEngine.Screen.width / UnityEngine.Screen.height;
                var changed = ratio !== this.lastScreenRatio;
                if (changed) {
                    this.isCurrentlyPortrait = ratio < 1.0;
                }
                this.lastScreenRatio = ratio;
                return changed;
            },
            /*BlockCraft.OrientationManager.CheckIfPortrait end.*/


        }
    });
    /*BlockCraft.OrientationManager end.*/

    /*BlockCraft.PlaySoundEverySeconds start.*/
    Bridge.define("BlockCraft.PlaySoundEverySeconds", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            soundToPlay: null,
            interval: 0,
            audioSource: null,
            isPlaying: false
        },
        ctors: {
            init: function () {
                this.interval = 5.0;
                this.isPlaying = true;
            }
        },
        methods: {
            /*BlockCraft.PlaySoundEverySeconds.Start start.*/
            Start: function () {
                this.audioSource = this.gameObject.AddComponent(UnityEngine.AudioSource);
                this.audioSource.playOnAwake = false;
                this.audioSource.clip = this.soundToPlay;
                this.StartCoroutine$1(this.PlaySoundRepeatedly());
            },
            /*BlockCraft.PlaySoundEverySeconds.Start end.*/

            /*BlockCraft.PlaySoundEverySeconds.PlaySoundRepeatedly start.*/
            PlaySoundRepeatedly: function () {
                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    if ( this.isPlaying ) {
                                            $step = 1;
                                            continue;
                                        } 
                                        $step = 3;
                                        continue;
                                }
                                case 1: {
                                    if (this.soundToPlay != null) {
                                            this.audioSource.Play();
                                        }
                                        $enumerator.current = new UnityEngine.WaitForSeconds(this.interval);
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    
                                        $step = 0;
                                        continue;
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
            /*BlockCraft.PlaySoundEverySeconds.PlaySoundRepeatedly end.*/

            /*BlockCraft.PlaySoundEverySeconds.StopPlaying start.*/
            StopPlaying: function () {
                this.isPlaying = false;
            },
            /*BlockCraft.PlaySoundEverySeconds.StopPlaying end.*/

            /*BlockCraft.PlaySoundEverySeconds.StartPlaying start.*/
            StartPlaying: function () {
                if (this.isPlaying) {
                    return;
                }
                this.isPlaying = true;
                this.StartCoroutine$1(this.PlaySoundRepeatedly());
            },
            /*BlockCraft.PlaySoundEverySeconds.StartPlaying end.*/


        }
    });
    /*BlockCraft.PlaySoundEverySeconds end.*/

    /*BlockCraft.SoundManager start.*/
    Bridge.define("BlockCraft.SoundManager", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                Instance: null
            }
        },
        fields: {
            jumpSound: null,
            clickSound: null,
            moveLoopSound: null,
            wallHitSound: null,
            sfxVolume: 0,
            sfxAudioSource: null,
            loopAudioSource: null
        },
        ctors: {
            init: function () {
                this.sfxVolume = 1.0;
            }
        },
        methods: {
            /*BlockCraft.SoundManager.Awake start.*/
            Awake: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.SoundManager.Instance, null) && UnityEngine.MonoBehaviour.op_Inequality(BlockCraft.SoundManager.Instance, this)) {
                    UnityEngine.MonoBehaviour.Destroy(this.gameObject);
                    return;
                }
                BlockCraft.SoundManager.Instance = this;
                this.sfxAudioSource = this.gameObject.AddComponent(UnityEngine.AudioSource);
                this.loopAudioSource = this.gameObject.AddComponent(UnityEngine.AudioSource);
                this.loopAudioSource.loop = true;
            },
            /*BlockCraft.SoundManager.Awake end.*/

            /*BlockCraft.SoundManager.PlaySFX start.*/
            PlaySFX: function (clip) {
                if (clip != null) {
                    this.sfxAudioSource.PlayOneShot$1(clip, this.sfxVolume);
                }
            },
            /*BlockCraft.SoundManager.PlaySFX end.*/

            /*BlockCraft.SoundManager.PlayLoop start.*/
            PlayLoop: function (clip) {
                if (clip == null || Bridge.referenceEquals(this.loopAudioSource.clip, clip)) {
                    return;
                }
                this.loopAudioSource.clip = clip;
                this.loopAudioSource.volume = this.sfxVolume;
                this.loopAudioSource.Play();
            },
            /*BlockCraft.SoundManager.PlayLoop end.*/

            /*BlockCraft.SoundManager.StopLoop start.*/
            StopLoop: function () {
                if (this.loopAudioSource.clip == null) {
                    return;
                }
                this.loopAudioSource.Stop();
                this.loopAudioSource.clip = null;
            },
            /*BlockCraft.SoundManager.StopLoop end.*/


        }
    });
    /*BlockCraft.SoundManager end.*/

    /*BlockCraft.SwipeLook start.*/
    Bridge.define("BlockCraft.SwipeLook", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                None: 0,
                Mouse: 0
            },
            ctors: {
                init: function () {
                    this.None = -1000;
                    this.Mouse = -1;
                }
            }
        },
        fields: {
            playerCamera: null,
            degreesPerScreenWidth: 0,
            minPitch: 0,
            maxPitch: 0,
            invertX: false,
            invertY: false,
            hits: null,
            activePointer: 0,
            lastPosition: null,
            pitch: 0
        },
        ctors: {
            init: function () {
                this.lastPosition = new UnityEngine.Vector2();
                this.degreesPerScreenWidth = 150.0;
                this.minPitch = -35.0;
                this.maxPitch = 50.0;
                this.hits = new (System.Collections.Generic.List$1(UnityEngine.EventSystems.RaycastResult)).ctor();
                this.activePointer = -1000;
            }
        },
        methods: {
            /*BlockCraft.SwipeLook.Start start.*/
            Start: function () {
                if (UnityEngine.Component.op_Equality(this.playerCamera, null)) {
                    this.enabled = false;
                    return;
                }
                this.pitch = UnityEngine.Mathf.DeltaAngle(0.0, this.playerCamera.localEulerAngles.x);
            },
            /*BlockCraft.SwipeLook.Start end.*/

            /*BlockCraft.SwipeLook.OnDisable start.*/
            OnDisable: function () {
                this.activePointer = BlockCraft.SwipeLook.None;
            },
            /*BlockCraft.SwipeLook.OnDisable end.*/

            /*BlockCraft.SwipeLook.Update start.*/
            Update: function () {
                if (UnityEngine.Input.touchCount > 0) {
                    for (var i = 0; i < UnityEngine.Input.touchCount; i = (i + 1) | 0) {
                        var touch = UnityEngine.Input.GetTouch(i);
                        if (touch.phase === UnityEngine.TouchPhase.Began) {
                            this.Press(touch.fingerId, touch.position);
                        } else {
                            if (touch.phase === UnityEngine.TouchPhase.Ended || touch.phase === UnityEngine.TouchPhase.Canceled) {
                                this.Release(touch.fingerId);
                            } else {
                                this.Move(touch.fingerId, touch.position);
                            }
                        }
                    }
                    return;
                }

                var mouse = UnityEngine.Vector2.FromVector3(UnityEngine.Input.mousePosition.$clone());
                if (UnityEngine.Input.GetMouseButtonDown(0)) {
                    this.Press(BlockCraft.SwipeLook.Mouse, mouse);
                } else {
                    if (UnityEngine.Input.GetMouseButton(0)) {
                        this.Move(BlockCraft.SwipeLook.Mouse, mouse);
                    } else {
                        this.activePointer = BlockCraft.SwipeLook.None;
                    }
                }
            },
            /*BlockCraft.SwipeLook.Update end.*/

            /*BlockCraft.SwipeLook.Press start.*/
            Press: function (pointer, position) {
                if (this.activePointer !== BlockCraft.SwipeLook.None || this.IsOverControl(position)) {
                    return;
                }
                this.activePointer = pointer;
                this.lastPosition = position.$clone();
            },
            /*BlockCraft.SwipeLook.Press end.*/

            /*BlockCraft.SwipeLook.Move start.*/
            Move: function (pointer, position) {
                if (pointer !== this.activePointer) {
                    return;
                }
                var delta = (position.$clone().sub( this.lastPosition )).scale( (this.degreesPerScreenWidth / UnityEngine.Screen.width) );
                this.lastPosition = position.$clone();
                this.transform.Rotate(0.0, this.invertX ? -delta.x : delta.x, 0.0);
                this.pitch = Math.max(this.minPitch, Math.min(this.pitch + (this.invertY ? delta.y : -delta.y), this.maxPitch));
                this.playerCamera.localEulerAngles = new pc.Vec3( this.pitch, 0.0, 0.0 );
            },
            /*BlockCraft.SwipeLook.Move end.*/

            /*BlockCraft.SwipeLook.Release start.*/
            Release: function (pointer) {
                if (pointer === this.activePointer) {
                    this.activePointer = BlockCraft.SwipeLook.None;
                }
            },
            /*BlockCraft.SwipeLook.Release end.*/

            /*BlockCraft.SwipeLook.IsOverControl start.*/
            IsOverControl: function (position) {
                var $t;
                var system = UnityEngine.EventSystems.EventSystem.current;
                if (UnityEngine.MonoBehaviour.op_Equality(system, null)) {
                    return false;
                }
                var data = new UnityEngine.EventSystems.PointerEventData(system);
                data.position = position.$clone();
                this.hits.clear();
                system.RaycastAll(data, this.hits);
                $t = Bridge.getEnumerator(this.hits);
                try {
                    while ($t.moveNext()) {
                        var hit = $t.Current.$clone();
                        if (UnityEngine.MonoBehaviour.op_Inequality(hit.gameObject.GetComponentInParent(UnityEngine.UI.Selectable), null) || UnityEngine.MonoBehaviour.op_Inequality(hit.gameObject.GetComponentInParent(BlockCraft.Joystick), null)) {
                            return true;
                        }
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                return false;
            },
            /*BlockCraft.SwipeLook.IsOverControl end.*/


        }
    });
    /*BlockCraft.SwipeLook end.*/

    /*BlockCraft.TransformByOrientation start.*/
    Bridge.define("BlockCraft.TransformByOrientation", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            portraitTrans: null,
            landscapeTrans: null,
            tossOut: false
        },
        methods: {
            /*BlockCraft.TransformByOrientation.Start start.*/
            Start: function () {
                BlockCraft.OrientationManager.addOrientationChangeEvent(Bridge.fn.cacheBind(this, this.ChangeTransformOrientation));
                this.ChangeTransformOrientation(BlockCraft.OrientationManager.Instance.IsCurrentlyPortrait);
            },
            /*BlockCraft.TransformByOrientation.Start end.*/

            /*BlockCraft.TransformByOrientation.OnDestroy start.*/
            OnDestroy: function () {
                BlockCraft.OrientationManager.removeOrientationChangeEvent(Bridge.fn.cacheBind(this, this.ChangeTransformOrientation));
            },
            /*BlockCraft.TransformByOrientation.OnDestroy end.*/

            /*BlockCraft.TransformByOrientation.ChangeTransformOrientation start.*/
            ChangeTransformOrientation: function (portrait) {
                this.transform.SetParent(portrait ? this.portraitTrans : this.landscapeTrans);
                this.transform.localScale = new pc.Vec3( 1, 1, 1 );
                this.transform.localPosition = pc.Vec3.ZERO.clone();
                if (this.tossOut) {
                    this.transform.SetParent(null);
                }
            },
            /*BlockCraft.TransformByOrientation.ChangeTransformOrientation end.*/


        }
    });
    /*BlockCraft.TransformByOrientation end.*/

    /*BlockCraft.UnifiedPlayerMovement start.*/
    Bridge.define("BlockCraft.UnifiedPlayerMovement", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            joystick: null,
            moveSpeed: 0,
            playerCamera: null,
            rotationSensitivity: 0,
            jumpForce: 0,
            wallLayer: null,
            animator: null,
            groundDistance: 0,
            groundLayer: null,
            player: null,
            startingPoint: null,
            rb: null,
            isGrounded: false
        },
        ctors: {
            init: function () {
                this.wallLayer = new UnityEngine.LayerMask();
                this.groundLayer = new UnityEngine.LayerMask();
                this.moveSpeed = 5.0;
                this.rotationSensitivity = 5.0;
                this.jumpForce = 10.0;
                this.groundDistance = 1.1;
            }
        },
        methods: {
            /*BlockCraft.UnifiedPlayerMovement.Start start.*/
            Start: function () {
                this.rb = this.GetComponent(UnityEngine.Rigidbody);
            },
            /*BlockCraft.UnifiedPlayerMovement.Start end.*/

            /*BlockCraft.UnifiedPlayerMovement.Update start.*/
            Update: function () {
                this.isGrounded = UnityEngine.Physics.Raycast$2(this.transform.position, pc.Vec3.DOWN.clone(), this.groundDistance, UnityEngine.LayerMask.op_Implicit(this.groundLayer.$clone()));
                this.HandleMovement();
            },
            /*BlockCraft.UnifiedPlayerMovement.Update end.*/

            /*BlockCraft.UnifiedPlayerMovement.HandleMovement start.*/
            HandleMovement: function () {
                var h = this.joystick.Horizontal;
                var v = this.joystick.Vertical;
                var turning = Math.abs(h) > 0.1;
                var moving = Math.abs(v) > 0.1;

                if (turning || moving) {
                    BlockCraft.SoundManager.Instance.PlayLoop(BlockCraft.SoundManager.Instance.moveLoopSound);
                } else {
                    BlockCraft.SoundManager.Instance.StopLoop();
                }

                if (turning) {
                    this.transform.Rotate(0.0, h * this.rotationSensitivity * UnityEngine.Time.deltaTime, 0.0);
                }
                if (moving) {
                    var move = this.transform.forward.$clone().clone().scale( v ).clone().scale( this.moveSpeed ).clone().scale( UnityEngine.Time.deltaTime );
                    this.rb.MovePosition(this.transform.position.$clone().add( move ));
                    this.PreventWallPenetration(move);
                }
                if (this.HasParameter("MoveSpeed")) {
                    this.animator.SetFloat$1("MoveSpeed", Math.abs(v));
                }
            },
            /*BlockCraft.UnifiedPlayerMovement.HandleMovement end.*/

            /*BlockCraft.UnifiedPlayerMovement.PreventWallPenetration start.*/
            PreventWallPenetration: function (direction) {
                var hit = { v : new UnityEngine.RaycastHit() };
                if (!UnityEngine.Physics.Raycast$3(this.transform.position, direction, hit, 0.5, UnityEngine.LayerMask.op_Implicit(this.wallLayer.$clone()))) {
                    return;
                }
                this.StopBody();
                BlockCraft.SoundManager.Instance.PlaySFX(BlockCraft.SoundManager.Instance.wallHitSound);
            },
            /*BlockCraft.UnifiedPlayerMovement.PreventWallPenetration end.*/

            /*BlockCraft.UnifiedPlayerMovement.OnTriggerEnter start.*/
            OnTriggerEnter: function (other) {
                if (!other.CompareTag("Teleport") || UnityEngine.Component.op_Equality(this.startingPoint, null)) {
                    return;
                }
                this.StopBody();
                this.transform.position = this.startingPoint.position.$clone();
            },
            /*BlockCraft.UnifiedPlayerMovement.OnTriggerEnter end.*/

            /*BlockCraft.UnifiedPlayerMovement.Jump start.*/
            Jump: function () {
                if (this.isGrounded) {
                    this.rb.AddForce$1(pc.Vec3.UP.clone().clone().scale( this.jumpForce ), UnityEngine.ForceMode.Impulse);
                    if (this.HasParameter("Jump")) {
                        this.animator.SetTrigger$1("Jump");
                    }
                }
                BlockCraft.SoundManager.Instance.PlaySFX(BlockCraft.SoundManager.Instance.jumpSound);
            },
            /*BlockCraft.UnifiedPlayerMovement.Jump end.*/

            /*BlockCraft.UnifiedPlayerMovement.StopBody start.*/
            StopBody: function () {
                this.rb.velocity = pc.Vec3.ZERO.clone();
            },
            /*BlockCraft.UnifiedPlayerMovement.StopBody end.*/

            /*BlockCraft.UnifiedPlayerMovement.HasParameter start.*/
            HasParameter: function (parameterName) {
                var $t;
                if (UnityEngine.Component.op_Equality(this.animator, null) || !this.animator.isActiveAndEnabled) {
                    return false;
                }
                $t = Bridge.getEnumerator(this.animator.parameters);
                try {
                    while ($t.moveNext()) {
                        var p = $t.Current;
                        if (Bridge.referenceEquals(p.name, parameterName)) {
                            return true;
                        }
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                return false;
            },
            /*BlockCraft.UnifiedPlayerMovement.HasParameter end.*/


        }
    });
    /*BlockCraft.UnifiedPlayerMovement end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*BlockCraft.FixedJoystick start.*/
    Bridge.define("BlockCraft.FixedJoystick", {
        inherits: [BlockCraft.Joystick]
    });
    /*BlockCraft.FixedJoystick end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["BlockCraft","System","UnityEngine","UnityEngine.UI","System.Collections","System.Collections.Generic","UnityEngine.EventSystems"];

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*BlockCraft.AxisOptions start.*/
    $m("BlockCraft.AxisOptions", function () { return {"att":257,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"Both","is":true,"t":4,"rt":$n[0].AxisOptions,"sn":"Both","box":function ($v) { return Bridge.box($v, BlockCraft.AxisOptions, System.Enum.toStringFn(BlockCraft.AxisOptions));}},{"a":2,"n":"Horizontal","is":true,"t":4,"rt":$n[0].AxisOptions,"sn":"Horizontal","box":function ($v) { return Bridge.box($v, BlockCraft.AxisOptions, System.Enum.toStringFn(BlockCraft.AxisOptions));}},{"a":2,"n":"Vertical","is":true,"t":4,"rt":$n[0].AxisOptions,"sn":"Vertical","box":function ($v) { return Bridge.box($v, BlockCraft.AxisOptions, System.Enum.toStringFn(BlockCraft.AxisOptions));}}]}; }, $n);
    /*BlockCraft.AxisOptions end.*/

    /*BlockCraft.CrosshairCreator start.*/
    $m("BlockCraft.CrosshairCreator", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"CreateCrosshair","t":8,"sn":"CreateCrosshair","rt":$n[1].Void},{"a":1,"n":"CreateLine","t":8,"pi":[{"n":"lineName","pt":$n[1].String,"ps":0},{"n":"size","pt":$n[2].Vector2,"ps":1}],"sn":"CreateLine","rt":$n[3].Image,"p":[$n[1].String,$n[2].Vector2]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"at":[new UnityEngine.HeaderAttribute("Crosshair Settings")],"a":2,"n":"canvas","t":4,"rt":$n[2].Canvas,"sn":"canvas"},{"a":1,"n":"crosshair","t":4,"rt":$n[2].GameObject,"sn":"crosshair"},{"a":2,"n":"crosshairSize","t":4,"rt":$n[1].Single,"sn":"crosshairSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"defaultColor","t":4,"rt":$n[2].Color,"sn":"defaultColor"},{"a":1,"n":"horizontalImage","t":4,"rt":$n[3].Image,"sn":"horizontalImage"},{"a":2,"n":"interactiveColor","t":4,"rt":$n[2].Color,"sn":"interactiveColor"},{"a":2,"n":"lineWidth","t":4,"rt":$n[1].Single,"sn":"lineWidth","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"raycastDistance","t":4,"rt":$n[1].Single,"sn":"raycastDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"verticalImage","t":4,"rt":$n[3].Image,"sn":"verticalImage"}]}; }, $n);
    /*BlockCraft.CrosshairCreator end.*/

    /*BlockCraft.DisableOnTap start.*/
    $m("BlockCraft.DisableOnTap", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void}]}; }, $n);
    /*BlockCraft.DisableOnTap end.*/

    /*BlockCraft.Door start.*/
    $m("BlockCraft.Door", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"OnMouseDown","t":8,"sn":"OnMouseDown","rt":$n[1].Void},{"a":1,"n":"PlaySound","t":8,"sn":"PlaySound","rt":$n[1].Void},{"a":1,"n":"ShowObjectTemporarily","t":8,"sn":"ShowObjectTemporarily","rt":$n[4].IEnumerator},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"audioSource","t":4,"rt":$n[2].AudioSource,"sn":"audioSource"},{"a":2,"n":"displayTime","t":4,"rt":$n[1].Single,"sn":"displayTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Object Settings")],"a":2,"n":"objectToShow","t":4,"rt":$n[2].GameObject,"sn":"objectToShow"},{"at":[new UnityEngine.HeaderAttribute("Sound Settings")],"a":2,"n":"soundToPlay","t":4,"rt":$n[2].AudioClip,"sn":"soundToPlay"}]}; }, $n);
    /*BlockCraft.Door end.*/

    /*BlockCraft.EndcardManagement start.*/
    $m("BlockCraft.EndcardManagement", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":2,"n":"SendToStore","t":8,"sn":"SendToStore","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":2,"n":"Config","t":4,"rt":$n[1].Int32,"sn":"Config","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[0].EndcardManagement,"sn":"Instance"},{"a":2,"n":"autoRedirectEndcard","t":4,"rt":$n[1].Boolean,"sn":"autoRedirectEndcard","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"automaticRedirectTimeWindow","t":4,"rt":$n[1].Single,"sn":"automaticRedirectTimeWindow","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"bannerButton","t":4,"rt":$n[2].GameObject,"sn":"bannerButton"},{"a":2,"n":"configName","t":4,"rt":$n[1].String,"sn":"configName"},{"a":2,"n":"endcard","t":4,"rt":$n[2].GameObject,"sn":"endcard"},{"a":2,"n":"useBanner","t":4,"rt":$n[1].Boolean,"sn":"useBanner","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*BlockCraft.EndcardManagement end.*/

    /*BlockCraft.FixedJoystick start.*/
    $m("BlockCraft.FixedJoystick", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*BlockCraft.FixedJoystick end.*/

    /*BlockCraft.GameManager start.*/
    $m("BlockCraft.GameManager", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"AreAllTrackedObjectsDisabled","t":8,"sn":"AreAllTrackedObjectsDisabled","rt":$n[1].Boolean,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"TriggerVictory","t":8,"sn":"TriggerVictory","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"at":[new UnityEngine.TooltipAttribute("The original playable uses double gravity. Applied at runtime so project settings stay untouched.")],"a":2,"n":"gravity","t":4,"rt":$n[2].Vector3,"sn":"gravity"},{"a":2,"n":"trackedObjects","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"trackedObjects"},{"a":2,"n":"victoryObject","t":4,"rt":$n[2].GameObject,"sn":"victoryObject"},{"a":1,"n":"victoryTriggered","t":4,"rt":$n[1].Boolean,"sn":"victoryTriggered","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*BlockCraft.GameManager end.*/

    /*BlockCraft.InteractiveObject start.*/
    $m("BlockCraft.InteractiveObject", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"IsPlayerWithinSquare","t":8,"pi":[{"n":"p","pt":$n[2].Vector3,"ps":0}],"sn":"IsPlayerWithinSquare","rt":$n[1].Boolean,"p":[$n[2].Vector3],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"OnMouseDown","t":8,"sn":"OnMouseDown","rt":$n[1].Void},{"a":1,"n":"SetAll","is":true,"t":8,"pi":[{"n":"objects","pt":$n[5].List$1(UnityEngine.GameObject),"ps":0},{"n":"active","pt":$n[1].Boolean,"ps":1}],"sn":"SetAll","rt":$n[1].Void,"p":[$n[5].List$1(UnityEngine.GameObject),$n[1].Boolean]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"callSendToStoreOnClick","t":4,"rt":$n[1].Boolean,"sn":"callSendToStoreOnClick","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"detectionRange","is":true,"t":4,"rt":$n[1].Single,"sn":"detectionRange","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("End the game here: LunaController shows its invisible full screen CTA button.")],"a":2,"n":"endGameOnClick","t":4,"rt":$n[1].Boolean,"sn":"endGameOnClick","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"isPlayerNearby","t":4,"rt":$n[1].Boolean,"sn":"isPlayerNearby","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"objectsToEnableOnClick","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"objectsToEnableOnClick"},{"a":2,"n":"objectsToEnableOnProximity","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"objectsToEnableOnProximity"},{"a":2,"n":"objectsTodesbleOnClick","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"objectsTodesbleOnClick"},{"a":1,"n":"player","t":4,"rt":$n[2].GameObject,"sn":"player"}]}; }, $n);
    /*BlockCraft.InteractiveObject end.*/

    /*BlockCraft.Joystick start.*/
    $m("BlockCraft.Joystick", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"EaseOut","is":true,"t":8,"pi":[{"n":"t","pt":$n[1].Single,"ps":0}],"sn":"EaseOut","rt":$n[1].Single,"p":[$n[1].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"MoveRoutine","t":8,"pi":[{"n":"target","pt":$n[2].Vector2,"ps":0},{"n":"duration","pt":$n[1].Single,"ps":1}],"sn":"MoveRoutine","rt":$n[4].IEnumerator,"p":[$n[2].Vector2,$n[1].Single]},{"a":1,"n":"MoveTo","t":8,"pi":[{"n":"target","pt":$n[2].Vector2,"ps":0},{"n":"duration","pt":$n[1].Single,"ps":1}],"sn":"MoveTo","rt":$n[1].Void,"p":[$n[2].Vector2,$n[1].Single]},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"eventData","pt":$n[6].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[1].Void,"p":[$n[6].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"eventData","pt":$n[6].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[1].Void,"p":[$n[6].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"eventData","pt":$n[6].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[1].Void,"p":[$n[6].PointerEventData]},{"a":1,"n":"ScaleRoutine","t":8,"pi":[{"n":"target","pt":$n[2].Vector3,"ps":0},{"n":"duration","pt":$n[1].Single,"ps":1}],"sn":"ScaleRoutine","rt":$n[4].IEnumerator,"p":[$n[2].Vector3,$n[1].Single]},{"a":1,"n":"ScaleTo","t":8,"pi":[{"n":"target","pt":$n[1].Single,"ps":0}],"sn":"ScaleTo","rt":$n[1].Void,"p":[$n[1].Single]},{"a":1,"n":"Snap","is":true,"t":8,"pi":[{"n":"v","pt":$n[1].Single,"ps":0}],"sn":"Snap","rt":$n[1].Single,"p":[$n[1].Single],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":2,"n":"Horizontal","t":16,"rt":$n[1].Single,"g":{"a":2,"n":"get_Horizontal","t":8,"rt":$n[1].Single,"fg":"Horizontal","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"Horizontal"},{"a":2,"n":"Vertical","t":16,"rt":$n[1].Single,"g":{"a":2,"n":"get_Vertical","t":8,"rt":$n[1].Single,"fg":"Vertical","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},"fn":"Vertical"},{"a":2,"n":"animationDuration","t":4,"rt":$n[1].Single,"sn":"animationDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"axisOptions","t":4,"rt":$n[0].AxisOptions,"sn":"axisOptions","box":function ($v) { return Bridge.box($v, BlockCraft.AxisOptions, System.Enum.toStringFn(BlockCraft.AxisOptions));}},{"a":2,"n":"background","t":4,"rt":$n[2].RectTransform,"sn":"background"},{"a":1,"n":"canvas","t":4,"rt":$n[2].Canvas,"sn":"canvas"},{"a":2,"n":"deadZone","t":4,"rt":$n[1].Single,"sn":"deadZone","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"handleRange","t":4,"rt":$n[1].Single,"sn":"handleRange","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"handleScaleOnRelease","t":4,"rt":$n[1].Single,"sn":"handleScaleOnRelease","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"handleScaleOnTouch","t":4,"rt":$n[1].Single,"sn":"handleScaleOnTouch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"input","t":4,"rt":$n[2].Vector2,"sn":"input"},{"a":2,"n":"joystickHandle","t":4,"rt":$n[2].RectTransform,"sn":"joystickHandle"},{"a":1,"n":"moveRoutine","t":4,"rt":$n[2].Coroutine,"sn":"moveRoutine"},{"a":1,"n":"scaleRoutine","t":4,"rt":$n[2].Coroutine,"sn":"scaleRoutine"},{"a":2,"n":"snapX","t":4,"rt":$n[1].Boolean,"sn":"snapX","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"snapY","t":4,"rt":$n[1].Boolean,"sn":"snapY","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*BlockCraft.Joystick end.*/

    /*BlockCraft.LunaController start.*/
    $m("BlockCraft.LunaController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"CountClicks","t":8,"sn":"CountClicks","rt":$n[1].Void},{"a":2,"n":"EndGame","t":8,"sn":"EndGame","rt":$n[1].Void},{"a":1,"n":"OnEndButton","t":8,"sn":"OnEndButton","rt":$n[1].Void},{"a":2,"n":"OnItemChosen","t":8,"pi":[{"n":"box","pt":$n[1].Int32,"ps":0}],"sn":"OnItemChosen","rt":$n[1].Void,"p":[$n[1].Int32]},{"a":2,"n":"OpenStore","t":8,"pi":[{"n":"reason","pt":$n[1].String,"ps":0}],"sn":"OpenStore","rt":$n[1].Void,"p":[$n[1].String]},{"a":1,"n":"SetupBgm","t":8,"sn":"SetupBgm","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":2,"n":"TapDown","t":8,"pi":[{"n":"position","pt":$n[2].Vector2,"ps":0}],"sn":"TapDown","rt":$n[1].Void,"p":[$n[2].Vector2]},{"a":2,"n":"TapUp","t":8,"pi":[{"n":"position","pt":$n[2].Vector2,"ps":0}],"sn":"TapUp","rt":$n[1].Void,"p":[$n[2].Vector2]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"IsEnded","t":16,"rt":$n[1].Boolean,"g":{"a":2,"n":"get_IsEnded","t":8,"rt":$n[1].Boolean,"fg":"IsEnded","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_IsEnded","t":8,"p":[$n[1].Boolean],"rt":$n[1].Void,"fs":"IsEnded"},"fn":"IsEnded"},{"a":2,"n":"StoreOpens","t":16,"rt":$n[1].Int32,"g":{"a":2,"n":"get_StoreOpens","t":8,"rt":$n[1].Int32,"fg":"StoreOpens","box":function ($v) { return Bridge.box($v, System.Int32);}},"s":{"a":1,"n":"set_StoreOpens","t":8,"p":[$n[1].Int32],"rt":$n[1].Void,"fs":"StoreOpens"},"fn":"StoreOpens"},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[0].LunaController,"sn":"Instance"},{"a":1,"n":"MaxTapMove","is":true,"t":4,"rt":$n[1].Single,"sn":"MaxTapMove","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"StoreCooldown","is":true,"t":4,"rt":$n[1].Single,"sn":"StoreCooldown","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("BGM clip", 2, "BGM")],"a":2,"n":"bgmClip","t":4,"rt":$n[2].AudioClip,"sn":"bgmClip"},{"at":[new UnityEngine.HeaderAttribute("BGM"),new UnityEngine.LunaPlaygroundFieldAttribute("BGM on", 0, "BGM", false, null)],"a":2,"n":"bgmEnabled","t":4,"rt":$n[1].Boolean,"sn":"bgmEnabled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.HeaderAttribute("References")],"a":2,"n":"bgmSource","t":4,"rt":$n[2].AudioSource,"sn":"bgmSource"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("BGM volume (0 - 1)", 1, "BGM", false, null)],"a":2,"n":"bgmVolume","t":4,"rt":$n[1].Single,"sn":"bgmVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Choosing an item opens the store"),new UnityEngine.LunaPlaygroundFieldAttribute("Box 1 (left) item to CTA", 2, "CTA", false, null)],"a":2,"n":"box1ItemToCta","t":4,"rt":$n[1].Boolean,"sn":"box1ItemToCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Box 2 (right) item to CTA", 3, "CTA", false, null)],"a":2,"n":"box2ItemToCta","t":4,"rt":$n[1].Boolean,"sn":"box2ItemToCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Box 3 (axe / sword) item to CTA", 4, "CTA", false, null)],"a":2,"n":"box3ItemToCta","t":4,"rt":$n[1].Boolean,"sn":"box3ItemToCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"clickCtaDone","t":4,"rt":$n[1].Boolean,"sn":"clickCtaDone","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"clicks","t":4,"rt":$n[1].Int32,"sn":"clicks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.HeaderAttribute("Click to CTA"),new UnityEngine.LunaPlaygroundFieldAttribute("Clicks to CTA (0 = off)", 0, "CTA", false, null)],"a":2,"n":"clicksToCta","t":4,"rt":$n[1].Int32,"sn":"clicksToCta","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.TooltipAttribute("Full screen invisible button, switched on when the time is up.")],"a":2,"n":"endCtaButton","t":4,"rt":$n[3].Button,"sn":"endCtaButton"},{"a":1,"n":"lastStoreTime","t":4,"rt":$n[1].Single,"sn":"lastStoreTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("In the Unity Editor only write a log line instead of opening the store.")],"a":2,"n":"logOnlyInEditor","t":4,"rt":$n[1].Boolean,"sn":"logOnlyInEditor","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Repeat click CTA", 1, "CTA", false, null)],"a":2,"n":"repeatClickCta","t":4,"rt":$n[1].Boolean,"sn":"repeatClickCta","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"tapStart","t":4,"rt":$n[2].Vector2,"sn":"tapStart"},{"a":1,"n":"tapValid","t":4,"rt":$n[1].Boolean,"sn":"tapValid","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.HeaderAttribute("Time end"),new UnityEngine.LunaPlaygroundFieldAttribute("Time end in seconds (0 = off)", 0, "Time End", false, null)],"a":2,"n":"timeEnd","t":4,"rt":$n[1].Single,"sn":"timeEnd","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"timer","t":4,"rt":$n[1].Single,"sn":"timer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"backing":true,"n":"<IsEnded>k__BackingField","t":4,"rt":$n[1].Boolean,"sn":"IsEnded","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"backing":true,"n":"<StoreOpens>k__BackingField","t":4,"rt":$n[1].Int32,"sn":"StoreOpens","box":function ($v) { return Bridge.box($v, System.Int32);}}]}; }, $n);
    /*BlockCraft.LunaController end.*/

    /*BlockCraft.OrientationManager start.*/
    $m("BlockCraft.OrientationManager", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":1,"n":"CheckIfPortrait","t":8,"sn":"CheckIfPortrait","rt":$n[1].Boolean,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"InitializeOrientation","t":8,"sn":"InitializeOrientation","rt":$n[4].IEnumerator},{"a":1,"n":"Notify","t":8,"sn":"Notify","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"IsCurrentlyPortrait","t":16,"rt":$n[1].Boolean,"g":{"a":2,"n":"get_IsCurrentlyPortrait","t":8,"rt":$n[1].Boolean,"fg":"IsCurrentlyPortrait","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsCurrentlyPortrait"},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[0].OrientationManager,"sn":"Instance"},{"a":1,"n":"isCurrentlyPortrait","t":4,"rt":$n[1].Boolean,"sn":"isCurrentlyPortrait","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"lastScreenRatio","t":4,"rt":$n[1].Single,"sn":"lastScreenRatio","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"OrientationChangeEvent","is":true,"t":2,"ad":{"a":2,"n":"add_OrientationChangeEvent","is":true,"t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addOrientationChangeEvent","rt":$n[1].Void,"p":[Function]},"r":{"a":2,"n":"remove_OrientationChangeEvent","is":true,"t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeOrientationChangeEvent","rt":$n[1].Void,"p":[Function]}}]}; }, $n);
    /*BlockCraft.OrientationManager end.*/

    /*BlockCraft.PlaySoundEverySeconds start.*/
    $m("BlockCraft.PlaySoundEverySeconds", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"PlaySoundRepeatedly","t":8,"sn":"PlaySoundRepeatedly","rt":$n[4].IEnumerator},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":2,"n":"StartPlaying","t":8,"sn":"StartPlaying","rt":$n[1].Void},{"a":2,"n":"StopPlaying","t":8,"sn":"StopPlaying","rt":$n[1].Void},{"a":1,"n":"audioSource","t":4,"rt":$n[2].AudioSource,"sn":"audioSource"},{"a":2,"n":"interval","t":4,"rt":$n[1].Single,"sn":"interval","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"isPlaying","t":4,"rt":$n[1].Boolean,"sn":"isPlaying","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"soundToPlay","t":4,"rt":$n[2].AudioClip,"sn":"soundToPlay"}]}; }, $n);
    /*BlockCraft.PlaySoundEverySeconds end.*/

    /*BlockCraft.SoundManager start.*/
    $m("BlockCraft.SoundManager", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[1].Void},{"a":2,"n":"PlayLoop","t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0}],"sn":"PlayLoop","rt":$n[1].Void,"p":[$n[2].AudioClip]},{"a":2,"n":"PlaySFX","t":8,"pi":[{"n":"clip","pt":$n[2].AudioClip,"ps":0}],"sn":"PlaySFX","rt":$n[1].Void,"p":[$n[2].AudioClip]},{"a":2,"n":"StopLoop","t":8,"sn":"StopLoop","rt":$n[1].Void},{"a":2,"n":"Instance","is":true,"t":4,"rt":$n[0].SoundManager,"sn":"Instance"},{"a":2,"n":"clickSound","t":4,"rt":$n[2].AudioClip,"sn":"clickSound"},{"a":2,"n":"jumpSound","t":4,"rt":$n[2].AudioClip,"sn":"jumpSound"},{"a":1,"n":"loopAudioSource","t":4,"rt":$n[2].AudioSource,"sn":"loopAudioSource"},{"a":2,"n":"moveLoopSound","t":4,"rt":$n[2].AudioClip,"sn":"moveLoopSound"},{"a":1,"n":"sfxAudioSource","t":4,"rt":$n[2].AudioSource,"sn":"sfxAudioSource"},{"a":2,"n":"sfxVolume","t":4,"rt":$n[1].Single,"sn":"sfxVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"wallHitSound","t":4,"rt":$n[2].AudioClip,"sn":"wallHitSound"}]}; }, $n);
    /*BlockCraft.SoundManager end.*/

    /*BlockCraft.SwipeLook start.*/
    $m("BlockCraft.SwipeLook", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"IsOverControl","t":8,"pi":[{"n":"position","pt":$n[2].Vector2,"ps":0}],"sn":"IsOverControl","rt":$n[1].Boolean,"p":[$n[2].Vector2],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"Move","t":8,"pi":[{"n":"pointer","pt":$n[1].Int32,"ps":0},{"n":"position","pt":$n[2].Vector2,"ps":1}],"sn":"Move","rt":$n[1].Void,"p":[$n[1].Int32,$n[2].Vector2]},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[1].Void},{"a":2,"n":"Press","t":8,"pi":[{"n":"pointer","pt":$n[1].Int32,"ps":0},{"n":"position","pt":$n[2].Vector2,"ps":1}],"sn":"Press","rt":$n[1].Void,"p":[$n[1].Int32,$n[2].Vector2]},{"a":2,"n":"Release","t":8,"pi":[{"n":"pointer","pt":$n[1].Int32,"ps":0}],"sn":"Release","rt":$n[1].Void,"p":[$n[1].Int32]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":1,"n":"Mouse","is":true,"t":4,"rt":$n[1].Int32,"sn":"Mouse","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"None","is":true,"t":4,"rt":$n[1].Int32,"sn":"None","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"activePointer","t":4,"rt":$n[1].Int32,"sn":"activePointer","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.TooltipAttribute("Degrees turned when dragging across the full screen width.")],"a":2,"n":"degreesPerScreenWidth","t":4,"rt":$n[1].Single,"sn":"degreesPerScreenWidth","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"hits","t":4,"rt":$n[5].List$1(UnityEngine.EventSystems.RaycastResult),"sn":"hits","ro":true},{"a":2,"n":"invertX","t":4,"rt":$n[1].Boolean,"sn":"invertX","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"invertY","t":4,"rt":$n[1].Boolean,"sn":"invertY","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"lastPosition","t":4,"rt":$n[2].Vector2,"sn":"lastPosition"},{"a":2,"n":"maxPitch","t":4,"rt":$n[1].Single,"sn":"maxPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"minPitch","t":4,"rt":$n[1].Single,"sn":"minPitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"pitch","t":4,"rt":$n[1].Single,"sn":"pitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"playerCamera","t":4,"rt":$n[2].Transform,"sn":"playerCamera"}]}; }, $n);
    /*BlockCraft.SwipeLook end.*/

    /*BlockCraft.TransformByOrientation start.*/
    $m("BlockCraft.TransformByOrientation", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"ChangeTransformOrientation","t":8,"pi":[{"n":"portrait","pt":$n[1].Boolean,"ps":0}],"sn":"ChangeTransformOrientation","rt":$n[1].Void,"p":[$n[1].Boolean]},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[1].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":2,"n":"landscapeTrans","t":4,"rt":$n[2].Transform,"sn":"landscapeTrans"},{"a":2,"n":"portraitTrans","t":4,"rt":$n[2].Transform,"sn":"portraitTrans"},{"a":2,"n":"tossOut","t":4,"rt":$n[1].Boolean,"sn":"tossOut","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*BlockCraft.TransformByOrientation end.*/

    /*BlockCraft.UnifiedPlayerMovement start.*/
    $m("BlockCraft.UnifiedPlayerMovement", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"HandleMovement","t":8,"sn":"HandleMovement","rt":$n[1].Void},{"a":1,"n":"HasParameter","t":8,"pi":[{"n":"parameterName","pt":$n[1].String,"ps":0}],"sn":"HasParameter","rt":$n[1].Boolean,"p":[$n[1].String],"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"Jump","t":8,"sn":"Jump","rt":$n[1].Void},{"a":1,"n":"OnTriggerEnter","t":8,"pi":[{"n":"other","pt":$n[2].Collider,"ps":0}],"sn":"OnTriggerEnter","rt":$n[1].Void,"p":[$n[2].Collider]},{"a":1,"n":"PreventWallPenetration","t":8,"pi":[{"n":"direction","pt":$n[2].Vector3,"ps":0}],"sn":"PreventWallPenetration","rt":$n[1].Void,"p":[$n[2].Vector3]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[1].Void},{"a":1,"n":"StopBody","t":8,"sn":"StopBody","rt":$n[1].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[1].Void},{"a":2,"n":"animator","t":4,"rt":$n[2].Animator,"sn":"animator"},{"a":2,"n":"groundDistance","t":4,"rt":$n[1].Single,"sn":"groundDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"groundLayer","t":4,"rt":$n[2].LayerMask,"sn":"groundLayer"},{"a":1,"n":"isGrounded","t":4,"rt":$n[1].Boolean,"sn":"isGrounded","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":2,"n":"joystick","t":4,"rt":$n[0].Joystick,"sn":"joystick"},{"a":2,"n":"jumpForce","t":4,"rt":$n[1].Single,"sn":"jumpForce","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"moveSpeed","t":4,"rt":$n[1].Single,"sn":"moveSpeed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"player","t":4,"rt":$n[2].GameObject,"sn":"player"},{"a":2,"n":"playerCamera","t":4,"rt":$n[2].Transform,"sn":"playerCamera"},{"a":1,"n":"rb","t":4,"rt":$n[2].Rigidbody,"sn":"rb"},{"a":2,"n":"rotationSensitivity","t":4,"rt":$n[1].Single,"sn":"rotationSensitivity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"startingPoint","t":4,"rt":$n[2].Transform,"sn":"startingPoint"},{"a":2,"n":"wallLayer","t":4,"rt":$n[2].LayerMask,"sn":"wallLayer"}]}; }, $n);
    /*BlockCraft.UnifiedPlayerMovement end.*/

    }});
