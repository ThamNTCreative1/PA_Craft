/**
 * @version 1.0.9818.28073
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

    /*LayoutSwitcher start.*/
    Bridge.define("LayoutSwitcher", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            canvas: null,
            items: null,
            background: null,
            dirtFill: null,
            stage: null,
            bgAspect: 0,
            groundRatio: 0,
            portraitGroundY: 0,
            portraitBgHeight: 0,
            portraitLift: null,
            liftRatio: 0,
            cells: null,
            cellSize: 0,
            cellSpacing: 0,
            colsLandscape: 0,
            colsPortrait: 0,
            lastW: 0,
            lastH: 0
        },
        ctors: {
            init: function () {
                this.bgAspect = 1.7768;
                this.groundRatio = 0.272;
                this.portraitGroundY = 900.0;
                this.portraitBgHeight = 1400.0;
                this.liftRatio = 0.45;
                this.cellSize = 125.0;
                this.cellSpacing = 14.0;
                this.colsLandscape = 3;
                this.colsPortrait = 4;
                this.lastW = -1;
                this.lastH = -1;
            }
        },
        methods: {
            /*LayoutSwitcher.OnEnable start.*/
            OnEnable: function () {
                this.lastW = -1;
            },
            /*LayoutSwitcher.OnEnable end.*/

            /*LayoutSwitcher.OnDisable start.*/
            OnDisable: function () { },
            /*LayoutSwitcher.OnDisable end.*/

            /*LayoutSwitcher.Update start.*/
            Update: function () {
                this.Refresh();
            },
            /*LayoutSwitcher.Update end.*/

            /*LayoutSwitcher.Refresh start.*/
            Refresh: function () {
                if (UnityEngine.Component.op_Equality(this.canvas, null)) {
                    return;
                }
                var cam = this.canvas.worldCamera;
                // Explicit casts: Luna's UnityEngine stub types these as float.
                var w = Bridge.Int.clip32(UnityEngine.Component.op_Inequality(cam, null) ? cam.pixelWidth : UnityEngine.Screen.width);
                var h = Bridge.Int.clip32(UnityEngine.Component.op_Inequality(cam, null) ? cam.pixelHeight : UnityEngine.Screen.height);
                if (w <= 0 || h <= 0) {
                    return;
                }
                if (w === this.lastW && h === this.lastH) {
                    return;
                }
                this.lastW = w;
                this.lastH = h;
                this.Apply(w, h);
            },
            /*LayoutSwitcher.Refresh end.*/

            /*LayoutSwitcher.Apply start.*/
            Apply: function (w, h) {
                var portrait = h > w;
                var refW = portrait ? 1080.0 : 1920.0;
                var refH = portrait ? 1920.0 : 1080.0;
                var s = Math.sqrt((w / refW) * (h / refH));
                this.canvas.scaleFactor = s;
                var cw = w / s;
                var ch = h / s;

                if (this.items != null) {
                    for (var i = 0; i < this.items.length; i = (i + 1) | 0) {
                        var it = this.items[i];
                        if (it == null || UnityEngine.Component.op_Equality(it.target, null)) {
                            continue;
                        }
                        var a = portrait ? it.anchorP.$clone() : it.anchorL.$clone();
                        var size = portrait ? it.sizeP.$clone() : it.sizeL.$clone();
                        var sc = portrait ? it.scaleP : it.scaleL;
                        it.target.anchorMin = a.$clone();
                        it.target.anchorMax = a.$clone();
                        it.target.anchoredPosition = portrait ? it.posP.$clone() : it.posL.$clone();
                        if (size.x > 0.0 && size.y > 0.0) {
                            it.target.sizeDelta = size.$clone();
                        }
                        it.target.localScale = new pc.Vec3( sc, sc, 1.0 );
                    }
                }

                var bgH;
                var groundY;
                if (portrait) {
                    bgH = this.portraitBgHeight;
                    if (bgH * this.bgAspect < cw) {
                        bgH = cw / this.bgAspect;
                    }
                    var extra = ch - 1920.0;
                    var lift = extra > 0.0 ? extra * this.liftRatio : 0.0;
                    groundY = this.portraitGroundY + lift;
                    if (this.portraitLift != null) {
                        for (var i1 = 0; i1 < this.portraitLift.length; i1 = (i1 + 1) | 0) {
                            if (UnityEngine.Component.op_Equality(this.portraitLift[i1], null)) {
                                continue;
                            }
                            var p = this.portraitLift[i1].anchoredPosition.$clone();
                            this.portraitLift[i1].anchoredPosition = new pc.Vec2( p.x, p.y + lift );
                        }
                    }
                } else {
                    bgH = ch;
                    if (bgH * this.bgAspect < cw) {
                        bgH = cw / this.bgAspect;
                    }
                    groundY = bgH * this.groundRatio;
                }
                if (UnityEngine.Component.op_Inequality(this.background, null)) {
                    this.background.sizeDelta = new pc.Vec2( bgH * this.bgAspect, bgH );
                    this.background.anchoredPosition = new pc.Vec2( 0.0, groundY );
                }
                if (UnityEngine.Component.op_Inequality(this.dirtFill, null)) {
                    var bottom = groundY - bgH * this.groundRatio;
                    this.dirtFill.sizeDelta = new pc.Vec2( 0.0, bottom > 0.0 ? bottom + 4.0 : 0.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.stage, null)) {
                    this.stage.anchoredPosition = new pc.Vec2( this.stage.anchoredPosition.x, groundY );
                }

                if (this.cells != null) {
                    var cols = portrait ? this.colsPortrait : this.colsLandscape;
                    if (cols < 1) {
                        cols = 1;
                    }
                    var step = this.cellSize + this.cellSpacing;
                    for (var i2 = 0; i2 < this.cells.length; i2 = (i2 + 1) | 0) {
                        if (UnityEngine.Component.op_Equality(this.cells[i2], null)) {
                            continue;
                        }
                        var c = i2 % cols;
                        var r = (Bridge.Int.div(i2, cols)) | 0;
                        this.cells[i2].anchoredPosition = new pc.Vec2( c * step + this.cellSize * 0.5, -(r * step + this.cellSize * 0.5) );
                    }
                }
            },
            /*LayoutSwitcher.Apply end.*/


        }
    });
    /*LayoutSwitcher end.*/

    /*LayoutSwitcher+Item start.*/
    Bridge.define("LayoutSwitcher.Item", {
        $kind: 1002,
        fields: {
            target: null,
            anchorL: null,
            posL: null,
            sizeL: null,
            scaleL: 0,
            anchorP: null,
            posP: null,
            sizeP: null,
            scaleP: 0
        },
        ctors: {
            init: function () {
                this.anchorL = new UnityEngine.Vector2();
                this.posL = new UnityEngine.Vector2();
                this.sizeL = new UnityEngine.Vector2();
                this.anchorP = new UnityEngine.Vector2();
                this.posP = new UnityEngine.Vector2();
                this.sizeP = new UnityEngine.Vector2();
                this.anchorL = new pc.Vec2( 0.5, 0.5 );
                this.scaleL = 1.0;
                this.anchorP = new pc.Vec2( 0.5, 0.5 );
                this.scaleP = 1.0;
            }
        }
    });
    /*LayoutSwitcher+Item end.*/

    /*LunaController start.*/
    Bridge.define("LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            gameTime: 0,
            bgm: null,
            bgmVolume: 0,
            bgmSource: null,
            playable: null,
            elapsed: 0,
            timeUp: false
        },
        ctors: {
            init: function () {
                this.gameTime = 30.0;
                this.bgmVolume = 0.6;
            }
        },
        methods: {
            /*LunaController.Start start.*/
            Start: function () {
                if (UnityEngine.Component.op_Equality(this.bgmSource, null)) {
                    this.bgmSource = this.GetComponent(UnityEngine.AudioSource);
                }
                if (UnityEngine.Component.op_Inequality(this.bgmSource, null) && this.bgm != null) {
                    this.bgmSource.clip = this.bgm;
                    this.bgmSource.loop = true;
                    this.bgmSource.volume = this.bgmVolume;
                    this.bgmSource.Play();
                }
            },
            /*LunaController.Start end.*/

            /*LunaController.Update start.*/
            Update: function () {
                if (this.timeUp || this.gameTime <= 0.0) {
                    return;
                }
                var dt = UnityEngine.Time.unscaledDeltaTime;
                if (dt > 0.1) {
                    dt = 0.1;
                }
                this.elapsed += dt;
                if (this.elapsed >= this.gameTime) {
                    this.timeUp = true;
                    UnityEngine.Debug.Log$1("[Playable] Time up -> GameEnded");
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.playable, null)) {
                        this.playable.EndGame();
                    } else {
                        Luna.Unity.LifeCycle.GameEnded();
                    }
                }
            },
            /*LunaController.Update end.*/


        }
    });
    /*LunaController end.*/

    /*PlayableController start.*/
    Bridge.define("PlayableController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            ctaButton: null,
            highlightCell: null,
            hand: null,
            playNow: null,
            showHand: false,
            handBase: null,
            ended: false
        },
        ctors: {
            init: function () {
                this.handBase = new UnityEngine.Vector2();
                this.showHand = true;
            }
        },
        methods: {
            /*PlayableController.Start start.*/
            Start: function () {
                Luna.Unity.LifeCycle.GameStarted();
                if (UnityEngine.MonoBehaviour.op_Inequality(this.ctaButton, null)) {
                    this.ctaButton.onClick.AddListener(Bridge.fn.cacheBind(this, this.OnCta));
                }
                if (UnityEngine.Component.op_Inequality(this.hand, null)) {
                    this.handBase = this.hand.anchoredPosition.$clone();
                    this.hand.gameObject.SetActive(this.showHand);
                }
            },
            /*PlayableController.Start end.*/

            /*PlayableController.Update start.*/
            Update: function () {
                var t = UnityEngine.Time.time;
                var k = (Math.sin(t * 6.0) + 1.0) * 0.5;
                if (UnityEngine.Component.op_Inequality(this.highlightCell, null)) {
                    var s = 1.0 + 0.08 * k;
                    this.highlightCell.localScale = new pc.Vec3( s, s, 1.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.hand, null)) {
                    this.hand.anchoredPosition = this.handBase.$clone().add( new pc.Vec2( 14.0, -14.0 ).scale( k ) );
                }
                if (UnityEngine.Component.op_Inequality(this.playNow, null)) {
                    var p = 1.0 + 0.05 * Math.sin(t * 4.0);
                    this.playNow.localScale = new pc.Vec3( p, p, 1.0 );
                }
            },
            /*PlayableController.Update end.*/

            /*PlayableController.OnCta start.*/
            OnCta: function () {
                UnityEngine.Debug.Log$1("[Playable] CTA -> InstallFullGame");
                this.EndGame();
                Luna.Unity.Playable.InstallFullGame();
            },
            /*PlayableController.OnCta end.*/

            /*PlayableController.EndGame start.*/
            EndGame: function () {
                if (this.ended) {
                    return;
                }
                this.ended = true;
                Luna.Unity.LifeCycle.GameEnded();
            },
            /*PlayableController.EndGame end.*/


        }
    });
    /*PlayableController end.*/

    /*SpriteFrameAnimator start.*/
    Bridge.define("SpriteFrameAnimator", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            target: null,
            frames: null,
            durations: null,
            defaultDuration: 0,
            index: 0,
            timer: 0
        },
        ctors: {
            init: function () {
                this.defaultDuration = 0.1;
            }
        },
        methods: {
            /*SpriteFrameAnimator.Awake start.*/
            Awake: function () {
                if (UnityEngine.MonoBehaviour.op_Equality(this.target, null)) {
                    this.target = this.GetComponent(UnityEngine.UI.Image);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.target, null) && this.frames != null && this.frames.length > 0) {
                    this.target.sprite = this.frames[0];
                }
            },
            /*SpriteFrameAnimator.Awake end.*/

            /*SpriteFrameAnimator.Update start.*/
            Update: function () {
                if (UnityEngine.MonoBehaviour.op_Equality(this.target, null) || this.frames == null || this.frames.length < 2) {
                    return;
                }
                var dt = UnityEngine.Time.deltaTime;
                if (dt > 0.1) {
                    dt = 0.1;
                }
                this.timer += dt;
                var d = this.Duration(this.index);
                while (this.timer >= d) {
                    this.timer -= d;
                    this.index = (this.index + 1) | 0;
                    if (this.index >= this.frames.length) {
                        this.index = 0;
                    }
                    this.target.sprite = this.frames[this.index];
                    d = this.Duration(this.index);
                }
            },
            /*SpriteFrameAnimator.Update end.*/

            /*SpriteFrameAnimator.Duration start.*/
            Duration: function (i) {
                var d = (this.durations != null && i < this.durations.length) ? this.durations[i] : this.defaultDuration;
                return d > 0.01 ? d : 0.01;
            },
            /*SpriteFrameAnimator.Duration end.*/


        }
    });
    /*SpriteFrameAnimator end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","UnityEngine","UnityEngine.UI"];

    /*LayoutSwitcher start.*/
    $m("LayoutSwitcher", function () { return {"nested":[LayoutSwitcher.Item],"att":1048577,"a":2,"at":[new UnityEngine.ExecuteAlwaysAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Apply","t":8,"pi":[{"n":"w","pt":$n[0].Int32,"ps":0},{"n":"h","pt":$n[0].Int32,"ps":1}],"sn":"Apply","rt":$n[0].Void,"p":[$n[0].Int32,$n[0].Int32]},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"Refresh","t":8,"sn":"Refresh","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"at":[new UnityEngine.HeaderAttribute("Background / ground"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"background","t":4,"rt":$n[1].RectTransform,"sn":"background"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"bgAspect","t":4,"rt":$n[0].Single,"sn":"bgAspect","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"canvas","t":4,"rt":$n[1].Canvas,"sn":"canvas"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cellSize","t":4,"rt":$n[0].Single,"sn":"cellSize","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cellSpacing","t":4,"rt":$n[0].Single,"sn":"cellSpacing","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.HeaderAttribute("Block grid (top-left anchored cells)"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"cells","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"cells"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"colsLandscape","t":4,"rt":$n[0].Int32,"sn":"colsLandscape","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"colsPortrait","t":4,"rt":$n[0].Int32,"sn":"colsPortrait","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"dirtFill","t":4,"rt":$n[1].RectTransform,"sn":"dirtFill"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"groundRatio","t":4,"rt":$n[0].Single,"sn":"groundRatio","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"items","t":4,"rt":System.Array.type(LayoutSwitcher.Item),"sn":"items"},{"a":1,"n":"lastH","t":4,"rt":$n[0].Int32,"sn":"lastH","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"lastW","t":4,"rt":$n[0].Int32,"sn":"lastW","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"liftRatio","t":4,"rt":$n[0].Single,"sn":"liftRatio","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"portraitBgHeight","t":4,"rt":$n[0].Single,"sn":"portraitBgHeight","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"portraitGroundY","t":4,"rt":$n[0].Single,"sn":"portraitGroundY","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Portrait screens taller than 1920: ground + these objects move up by (extra height * liftRatio)"),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"portraitLift","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"portraitLift"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"stage","t":4,"rt":$n[1].RectTransform,"sn":"stage"}]}; }, $n);
    /*LayoutSwitcher end.*/

    /*LayoutSwitcher+Item start.*/
    $m("LayoutSwitcher.Item", function () { return {"td":LayoutSwitcher,"att":1056770,"a":2,"at":[new System.SerializableAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"anchorL","t":4,"rt":$n[1].Vector2,"sn":"anchorL"},{"a":2,"n":"anchorP","t":4,"rt":$n[1].Vector2,"sn":"anchorP"},{"a":2,"n":"posL","t":4,"rt":$n[1].Vector2,"sn":"posL"},{"a":2,"n":"posP","t":4,"rt":$n[1].Vector2,"sn":"posP"},{"a":2,"n":"scaleL","t":4,"rt":$n[0].Single,"sn":"scaleL","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"scaleP","t":4,"rt":$n[0].Single,"sn":"scaleP","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":2,"n":"sizeL","t":4,"rt":$n[1].Vector2,"sn":"sizeL"},{"a":2,"n":"sizeP","t":4,"rt":$n[1].Vector2,"sn":"sizeP"},{"a":2,"n":"target","t":4,"rt":$n[1].RectTransform,"sn":"target"}]}; }, $n);
    /*LayoutSwitcher+Item end.*/

    /*LunaController start.*/
    $m("LunaController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"at":[new UnityEngine.TooltipAttribute("Background music. Replace this clip to change the BGM."),new UnityEngine.LunaPlaygroundAssetAttribute("BGM", 1, "Default")],"a":2,"n":"bgm","t":4,"rt":$n[1].AudioClip,"sn":"bgm"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"bgmSource","t":4,"rt":$n[1].AudioSource,"sn":"bgmSource"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("BGM Volume", 2, "Default", false, null),new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"bgmVolume","t":4,"rt":$n[0].Single,"sn":"bgmVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Seconds before the game ends (GameEnded). <= 0 = no time limit."),new UnityEngine.LunaPlaygroundFieldAttribute("Game Time (seconds)", 0, "Default", false, null)],"a":2,"n":"gameTime","t":4,"rt":$n[0].Single,"sn":"gameTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"playable","t":4,"rt":PlayableController,"sn":"playable"},{"a":1,"n":"timeUp","t":4,"rt":$n[0].Boolean,"sn":"timeUp","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*LunaController end.*/

    /*PlayableController start.*/
    $m("PlayableController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"EndGame","t":8,"sn":"EndGame","rt":$n[0].Void},{"a":2,"n":"OnCta","t":8,"sn":"OnCta","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ctaButton","t":4,"rt":$n[2].Button,"sn":"ctaButton"},{"a":1,"n":"ended","t":4,"rt":$n[0].Boolean,"sn":"ended","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hand","t":4,"rt":$n[1].RectTransform,"sn":"hand"},{"a":1,"n":"handBase","t":4,"rt":$n[1].Vector2,"sn":"handBase"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"highlightCell","t":4,"rt":$n[1].RectTransform,"sn":"highlightCell"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"playNow","t":4,"rt":$n[1].RectTransform,"sn":"playNow"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Show tutorial hand", 3, "Default", false, null)],"a":2,"n":"showHand","t":4,"rt":$n[0].Boolean,"sn":"showHand","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*PlayableController end.*/

    /*SpriteFrameAnimator start.*/
    $m("SpriteFrameAnimator", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"Duration","t":8,"pi":[{"n":"i","pt":$n[0].Int32,"ps":0}],"sn":"Duration","rt":$n[0].Single,"p":[$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"defaultDuration","t":4,"rt":$n[0].Single,"sn":"defaultDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.TooltipAttribute("Seconds per frame. Empty or shorter than frames -> uses defaultDuration."),new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"durations","t":4,"rt":$n[0].Array.type(System.Single),"sn":"durations"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"frames","t":4,"rt":System.Array.type(UnityEngine.Sprite),"sn":"frames"},{"a":1,"n":"index","t":4,"rt":$n[0].Int32,"sn":"index","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"target","t":4,"rt":$n[2].Image,"sn":"target"},{"a":1,"n":"timer","t":4,"rt":$n[0].Single,"sn":"timer","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*SpriteFrameAnimator end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    }});
