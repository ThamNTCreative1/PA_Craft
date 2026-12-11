if ( TRACE ) { TRACE( JSON.parse( '["BlockButtonPress#init","BlockButtonPress#PickBlockSprite","BlockButtonPress#OnPointerDown","BlockButtonPress#OnPointerUp","BlockButtonPress#OnDisable","BlockButtonPress#Release","BlockTapGuide#init","BlockTapGuide#init","BlockTapGuide#Awake","BlockTapGuide#LateUpdate","GameController#init","GameController#Start","GameController#Update","GameController#SetBuildProgress","GameController#OnBlockHoldChanged","GameController#ResetGuideTimer","GameController#SetGuideVisible","GameController#Launch","GameController#TotalXpHundredths","GameController#ShowXpGain","GameController#FlyBlock","GameController#ImpactPosition","GameController#Sparkle","GameController#ShowLevelTwo","GameController#CompletionSparkles","GameController#TwinkleAroundBuild","GameController#Pulse","GameController#OnDestroy","LayoutController#Start","LayoutController#Update","LayoutController#Fit","LunaController#init","LunaController#RegisterBlockClick","LunaController#Awake","LunaController#Start","LunaController#ClickCTA","LunaController#ShowEndCard","LunaController#EndGame"]' ) ); }
/**
 * @version 1.0.9840.32284
 * @copyright anton
 * @compiler Bridge.NET 17.9.42-luna
 */
Bridge.assembly("UnityScriptsCompiler", function ($asm, globals) {
    "use strict";

    /*BlockButtonPress start.*/
    Bridge.define("BlockButtonPress", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler],
        fields: {
            visual: null,
            blockIcons: null,
            restScale: null,
            pointerId: 0,
            held: false
        },
        events: {
            HoldChanged: null
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "BlockButtonPress#init", this ); }

                this.restScale = new UnityEngine.Vector3();
            }
        },
        methods: {
            /*BlockButtonPress.PickBlockSprite start.*/
            PickBlockSprite: function () {
if ( TRACE ) { TRACE( "BlockButtonPress#PickBlockSprite", this ); }

                return this.blockIcons[UnityEngine.Random.Range(0, this.blockIcons.length)].sprite;
            },
            /*BlockButtonPress.PickBlockSprite end.*/

            /*BlockButtonPress.OnPointerDown start.*/
            OnPointerDown: function (eventData) {
if ( TRACE ) { TRACE( "BlockButtonPress#OnPointerDown", this ); }

                if (this.held || eventData.button !== UnityEngine.EventSystems.PointerEventData.InputButton.Left) {
                    return;
                }
                this.held = true;
                this.pointerId = eventData.pointerId;
                this.restScale = this.visual.localScale.$clone();
                this.visual.localScale = this.restScale.$clone().clone().scale( 0.9 );
                if (!Bridge.staticEquals(this.HoldChanged, null)) {
                    this.HoldChanged(true);
                }
            },
            /*BlockButtonPress.OnPointerDown end.*/

            /*BlockButtonPress.OnPointerUp start.*/
            OnPointerUp: function (eventData) {
if ( TRACE ) { TRACE( "BlockButtonPress#OnPointerUp", this ); }

                if (eventData.pointerId === this.pointerId) {
                    this.Release();
                }
            },
            /*BlockButtonPress.OnPointerUp end.*/

            /*BlockButtonPress.OnDisable start.*/
            OnDisable: function () {
if ( TRACE ) { TRACE( "BlockButtonPress#OnDisable", this ); }

                this.Release();
            },
            /*BlockButtonPress.OnDisable end.*/

            /*BlockButtonPress.Release start.*/
            Release: function () {
if ( TRACE ) { TRACE( "BlockButtonPress#Release", this ); }

                if (!this.held) {
                    return;
                }
                this.visual.localScale = this.restScale.$clone();
                this.held = false;
                if (!Bridge.staticEquals(this.HoldChanged, null)) {
                    this.HoldChanged(false);
                }
            },
            /*BlockButtonPress.Release end.*/


        }
    });
    /*BlockButtonPress end.*/

    /*BlockTapGuide start.*/
    Bridge.define("BlockTapGuide", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                TapTime: 0,
                WaitTime: 0,
                MoveTime: 0
            },
            ctors: {
                init: function () {
if ( TRACE ) { TRACE( "BlockTapGuide#init", this ); }

                    this.TapTime = 0.24;
                    this.WaitTime = 0.2;
                    this.MoveTime = 0.4;
                }
            }
        },
        fields: {
            hand: null,
            portraitBlocks: null,
            landscapeBlocks: null,
            elapsed: 0,
            index: 0,
            restScale: null
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "BlockTapGuide#init", this ); }

                this.restScale = new UnityEngine.Vector3();
            }
        },
        methods: {
            /*BlockTapGuide.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "BlockTapGuide#Awake", this ); }

                this.restScale = this.hand.localScale.$clone();
            },
            /*BlockTapGuide.Awake end.*/

            /*BlockTapGuide.LateUpdate start.*/
            LateUpdate: function () {
if ( TRACE ) { TRACE( "BlockTapGuide#LateUpdate", this ); }

                var blocks = this.portraitBlocks[0].gameObject.activeInHierarchy ? this.portraitBlocks : this.landscapeBlocks;
                var stepTime = 0.840000033;
                this.elapsed += UnityEngine.Time.deltaTime;
                var steps = Math.floor(this.elapsed / stepTime);
                this.elapsed -= steps * stepTime;
                this.index = (((this.index + steps) | 0)) % blocks.length;

                var current = blocks[this.index];
                var next = blocks[(((this.index + 1) | 0)) % blocks.length];
                var from = current.TransformPoint$1(UnityEngine.Vector3.FromVector2(current.rect.center));
                var to = next.TransformPoint$1(UnityEngine.Vector3.FromVector2(next.rect.center));
                var move = pc.math.smoothstep(0.0, 1.0, (this.elapsed - BlockTapGuide.TapTime - BlockTapGuide.WaitTime) / BlockTapGuide.MoveTime);
                var press = this.elapsed < BlockTapGuide.TapTime ? Math.sin(UnityEngine.Mathf.PI * this.elapsed / BlockTapGuide.TapTime) : 0.0;
                this.hand.position = new pc.Vec3().lerp( from, to, move );
                this.hand.localPosition = this.hand.localPosition.$clone().add( new pc.Vec3( 28.0, -28.0 + (1.0 - press) * 12.0, 0.0 ) );
                this.hand.localScale = this.restScale.$clone().clone().scale( (1.0 - 0.18 * press) );
            },
            /*BlockTapGuide.LateUpdate end.*/


        }
    });
    /*BlockTapGuide end.*/

    /*GameController start.*/
    Bridge.define("GameController", {
        inherits: [UnityEngine.MonoBehaviour],
        statics: {
            fields: {
                GuideIdleDelay: 0
            },
            ctors: {
                init: function () {
if ( TRACE ) { TRACE( "GameController#init", this ); }

                    this.GuideIdleDelay = 5.0;
                }
            }
        },
        fields: {
            settings: null,
            build: null,
            xpBar: null,
            xpFill: null,
            xpGainTemplate: null,
            levelTwoLabel: null,
            blockButtons: null,
            effectLayer: null,
            blockTemplate: null,
            sparkleTemplate: null,
            impactDotTemplate: null,
            impactBurstTemplate: null,
            nextBuildButton: null,
            tapToBuildPrompt: null,
            tapGuide: null,
            clickSoundButtons: null,
            buttonClickSound: null,
            blockReceivedSound: null,
            buildCompleteSound: null,
            reveal: null,
            xpMaterial: null,
            requiredClicks: 0,
            launched: 0,
            delivered: 0,
            progress: 0,
            showGuideAt: 0,
            heldBlocks: 0
        },
        methods: {
            /*GameController.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "GameController#Start", this ); }

                var $t, $t1;
                this.nextBuildButton.gameObject.SetActive(false);
                this.StartCoroutine$1(this.Pulse(this.tapToBuildPrompt));
                this.requiredClicks = UnityEngine.Mathf.Max(1, this.settings.CompleteCount);
                this.reveal = new UnityEngine.Material.$ctor1(this.build.material);
                this.build.material = this.reveal;
                this.xpMaterial = new UnityEngine.Material.$ctor1(this.xpFill.material);
                this.xpFill.material = this.xpMaterial;
                var xpRect = this.xpFill.sprite.rect.$clone();
                this.xpMaterial.SetFloat$1("_Aspect", xpRect.width / xpRect.height);
                this.SetBuildProgress(0.0);
                $t = Bridge.getEnumerator(this.clickSoundButtons);
                try {
                    while ($t.moveNext()) {
                        var button = $t.Current;
                        button.onClick.AddListener(Bridge.fn.cacheBind(this.buttonClickSound, this.buttonClickSound.Play));
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                $t1 = Bridge.getEnumerator(this.blockButtons);
                try {
                    while ($t1.moveNext()) {
                        var button1 = $t1.Current;
                        var source = { v : button1 };
                        var press = { v : source.v.GetComponent(BlockButtonPress) };
                        press.v.addHoldChanged(Bridge.fn.cacheBind(this, this.OnBlockHoldChanged));
                        source.v.onClick.AddListener((function ($me, source, press) {
                            return Bridge.fn.bind($me, function () {
                                this.Launch(source.v, press.v);
                            });
                        })(this, source, press));
                    }
                } finally {
                    if (Bridge.is($t1, System.IDisposable)) {
                        $t1.System$IDisposable$Dispose();
                    }
                }
            },
            /*GameController.Start end.*/

            /*GameController.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "GameController#Update", this ); }

                var showGuide = this.launched < this.requiredClicks && this.heldBlocks === 0 && UnityEngine.Time.unscaledTime >= this.showGuideAt;
                this.SetGuideVisible(showGuide);
                var target = this.delivered / this.requiredClicks;
                if (this.progress >= target) {
                    return;
                }
                this.SetBuildProgress(UnityEngine.Mathf.MoveTowards(this.progress, target, UnityEngine.Time.deltaTime * UnityEngine.Mathf.Max(1.0, 5.0 / this.requiredClicks)));
                if (this.progress >= 1.0) {
                    this.StartCoroutine$1(this.CompletionSparkles());
                }
            },
            /*GameController.Update end.*/

            /*GameController.SetBuildProgress start.*/
            SetBuildProgress: function (value) {
if ( TRACE ) { TRACE( "GameController#SetBuildProgress", this ); }

                this.progress = value;
                this.reveal.SetFloat$1("_Progress", value);
                this.xpFill.fillAmount = value;
                this.xpMaterial.SetFloat$1("_Progress", value);
            },
            /*GameController.SetBuildProgress end.*/

            /*GameController.OnBlockHoldChanged start.*/
            OnBlockHoldChanged: function (held) {
if ( TRACE ) { TRACE( "GameController#OnBlockHoldChanged", this ); }

                this.heldBlocks = (this.heldBlocks + (held ? 1 : -1)) | 0;
                this.ResetGuideTimer();
            },
            /*GameController.OnBlockHoldChanged end.*/

            /*GameController.ResetGuideTimer start.*/
            ResetGuideTimer: function () {
if ( TRACE ) { TRACE( "GameController#ResetGuideTimer", this ); }

                this.showGuideAt = UnityEngine.Time.unscaledTime + GameController.GuideIdleDelay;
                this.SetGuideVisible(false);
            },
            /*GameController.ResetGuideTimer end.*/

            /*GameController.SetGuideVisible start.*/
            SetGuideVisible: function (visible) {
if ( TRACE ) { TRACE( "GameController#SetGuideVisible", this ); }

                if (this.tapGuide.gameObject.activeSelf !== visible) {
                    this.tapGuide.gameObject.SetActive(visible);
                }
                if (this.tapToBuildPrompt.gameObject.activeSelf === visible) {
                    return;
                }
                this.tapToBuildPrompt.gameObject.SetActive(visible);
                if (visible) {
                    this.StartCoroutine$1(this.Pulse(this.tapToBuildPrompt));
                }
            },
            /*GameController.SetGuideVisible end.*/

            /*GameController.Launch start.*/
            Launch: function (source, press) {
if ( TRACE ) { TRACE( "GameController#Launch", this ); }

                this.settings.RegisterBlockClick();
                this.ResetGuideTimer();
                if (this.launched >= this.requiredClicks) {
                    return;
                }
                this.launched = (this.launched + 1) | 0;
                var rect = source.image.rectTransform;
                var origin = this.effectLayer.InverseTransformPoint(rect.TransformPoint$1(UnityEngine.Vector3.FromVector2(rect.rect.center)));
                var height = (this.launched - 0.5) / this.requiredClicks;
                var blockCount = 5;
                var remaining = blockCount;
                var landed = Bridge.fn.bind(this, function (position) {
                    this.blockReceivedSound.PlayOneShot(this.blockReceivedSound.clip);
                    this.StartCoroutine$1(this.Sparkle(position));
                    remaining = (remaining - 1) | 0;
                    if (remaining === 0) {
                        var before = this.TotalXpHundredths(this.delivered);
                        this.delivered = (this.delivered + 1) | 0;
                        var gain = (this.TotalXpHundredths(this.delivered) - before) | 0;
                        if (gain > 0) {
                            this.StartCoroutine$1(this.ShowXpGain(gain));
                        }
                    }
                });

                var firstSlot = UnityEngine.Random.Range(0, blockCount);
                for (var i = 0; i < blockCount; i = (i + 1) | 0) {
                    // One immediate block gives tap feedback. The rest follow in a short scatter.
                    var delay = i === 0 ? 0.0 : UnityEngine.Random.Range$1(0.015, 0.13);
                    var slot = (((firstSlot + i) | 0)) % blockCount;
                    var across = (slot + UnityEngine.Random.Range$1(0.2, 0.8)) / blockCount;
                    var target = new pc.Vec2( pc.math.lerp(0.15, 0.85, across), Math.max(0, Math.min(1, height + UnityEngine.Random.Range$1(-0.35, 0.35) / this.requiredClicks)) );
                    this.StartCoroutine$1(this.FlyBlock(origin, press.PickBlockSprite(), target, delay, landed));
                }
            },
            /*GameController.Launch end.*/

            /*GameController.TotalXpHundredths start.*/
            TotalXpHundredths: function (completed) {
if ( TRACE ) { TRACE( "GameController#TotalXpHundredths", this ); }

                return Math.round(10000.0 * (completed / this.requiredClicks));
            },
            /*GameController.TotalXpHundredths end.*/

            /*GameController.ShowXpGain start.*/
            ShowXpGain: function (hundredths) {
if ( TRACE ) { TRACE( "GameController#ShowXpGain", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    label,
                    rect,
                    start,
                    tint,
                    fadeStart,
                    fadeTime,
                    time,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    label = UnityEngine.Object.Instantiate$1(UnityEngine.UI.Text, this.xpGainTemplate, this.xpGainTemplate.transform.parent, false);
                                        label.text = "+" + (System.Single.format((hundredths / 100.0), "0.##") || "") + " XP";
                                        label.gameObject.SetActive(true);
                                        rect = label.rectTransform;
                                        start = rect.anchoredPosition.$clone();
                                        tint = label.color.$clone();
                                        fadeStart = 0.5;
                                        fadeTime = 0.35;
                                        time = 0.0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( time < 0.85 ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 5;
                                    continue;
                                }
                                case 2: {
                                    rect.anchoredPosition = start.$clone().add( pc.Vec2.UP.clone().scale( (76.0 * time) ) );
                                        label.color = new pc.Color( tint.r, tint.g, tint.b, tint.a * (1.0 - pc.math.smoothstep(0.0, 1.0, (time - fadeStart) / fadeTime)) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    $step = 4;
                                    continue;
                                }
                                case 4: {
                                    time += UnityEngine.Time.deltaTime;
                                    $step = 1;
                                    continue;
                                }
                                case 5: {
                                    UnityEngine.MonoBehaviour.Destroy(label.gameObject);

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
            /*GameController.ShowXpGain end.*/

            /*GameController.FlyBlock start.*/
            FlyBlock: function (origin, sprite, target, delay, landed) {
if ( TRACE ) { TRACE( "GameController#FlyBlock", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    image,
                    block,
                    angle,
                    direction,
                    offset,
                    bend,
                    burstTime,
                    flightTime,
                    initialSize,
                    time,
                    burst,
                    fly,
                    start,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    if (delay > 0.0) {
                                            $step = 1;
                                            continue;
                                        } 
                                        $step = 3;
                                        continue;
                                }
                                case 1: {
                                    $enumerator.current = new UnityEngine.WaitForSeconds(delay);
                                        $step = 2;
                                        return true;
                                }
                                case 2: {
                                    $step = 3;
                                    continue;
                                }
                                case 3: {
                                    image = UnityEngine.Object.Instantiate$1(UnityEngine.UI.Image, this.blockTemplate, this.effectLayer, false);
                                        image.sprite = sprite;
                                        block = image.rectTransform;
                                        angle = UnityEngine.Random.Range$1(0.0, 6.28318548);
                                        direction = new pc.Vec3( Math.cos(angle), Math.sin(angle), 0.0 );
                                        offset = direction.$clone().clone().scale( UnityEngine.Random.Range$1(42.0, 128.0) );
                                        bend = new pc.Vec3( -direction.y, direction.x, 0.0 ).clone().scale( UnityEngine.Random.Range$1(-70.0, 70.0) );
                                        burstTime = UnityEngine.Random.Range$1(0.1, 0.25);
                                        flightTime = UnityEngine.Random.Range$1(0.31, 0.54);
                                        initialSize = UnityEngine.Random.Range$1(0.7, 1.18);
                                        image.gameObject.SetActive(true);

                                        time = 0.0;
                                        $step = 4;
                                        continue;
                                }
                                case 4: {
                                    if ( time < burstTime + flightTime ) {
                                            $step = 5;
                                            continue;
                                        }
                                    $step = 8;
                                    continue;
                                }
                                case 5: {
                                    burst = Math.max(0, Math.min(1, time / burstTime));
                                        fly = Math.max(0, Math.min(1, (time - burstTime) / flightTime));
                                        start = origin.$clone().add( offset.$clone().clone().scale( (burst * (2.0 - burst)) ) );
                                        block.localPosition = new pc.Vec3().lerp( start, this.ImpactPosition(target), fly * fly ).add( bend.$clone().clone().scale( (4.0 * fly * (1.0 - fly)) ) );
                                        block.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( initialSize ).clone().scale( pc.math.lerp(1.0, 0.45, fly) );
                                        $enumerator.current = null;
                                        $step = 6;
                                        return true;
                                }
                                case 6: {
                                    $step = 7;
                                    continue;
                                }
                                case 7: {
                                    time += UnityEngine.Time.deltaTime;
                                    $step = 4;
                                    continue;
                                }
                                case 8: {
                                    block.localPosition = this.ImpactPosition(target);
                                        landed(block.localPosition.$clone());
                                        UnityEngine.MonoBehaviour.Destroy(image.gameObject);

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
            /*GameController.FlyBlock end.*/

            /*GameController.ImpactPosition start.*/
            ImpactPosition: function (target) {
if ( TRACE ) { TRACE( "GameController#ImpactPosition", this ); }

                var rect = this.build.rectTransform;
                var local = new pc.Vec3( pc.math.lerp(rect.rect.xMin, rect.rect.xMax, target.x), pc.math.lerp(rect.rect.yMin, rect.rect.yMax, target.y), 0.0 );
                return this.effectLayer.InverseTransformPoint(rect.TransformPoint$1(local));
            },
            /*GameController.ImpactPosition end.*/

            /*GameController.Sparkle start.*/
            Sparkle: function (position) {
if ( TRACE ) { TRACE( "GameController#Sparkle", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    count,
                    fadeStart,
                    fadeDuration,
                    burst,
                    stars,
                    colors,
                    velocities,
                    phase,
                    template,
                    star,
                    angle,
                    time,
                    opacity,
                    rect,
                    color,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    count = 9;
                                        fadeStart = 1.0;
                                        fadeDuration = 0.4;
                                        burst = UnityEngine.Object.Instantiate$1(UnityEngine.RectTransform, this.impactBurstTemplate, this.effectLayer, false);
                                        burst.localPosition = position.$clone();
                                        burst.gameObject.SetActive(true);
                                        stars = System.Array.init(count, null, UnityEngine.UI.Image);
                                        colors = System.Array.init(count, function (){
                                            return new UnityEngine.Color();
                                        }, UnityEngine.Color);
                                        velocities = System.Array.init(count, function (){
                                            return new UnityEngine.Vector3();
                                        }, UnityEngine.Vector3);
                                        phase = UnityEngine.Random.Range$1(0.0, 6.28318548);
                                        for (var i = 0; i < count; i = (i + 1) | 0) {
                                            template = i % 2 === 1 ? this.impactDotTemplate : this.sparkleTemplate;
                                            star = UnityEngine.Object.Instantiate$1(UnityEngine.UI.Image, template, burst, false);
                                            star.gameObject.SetActive(true);
                                            stars[i] = star;
                                            colors[i] = star.color.$clone();
                                            angle = phase + (i + UnityEngine.Random.Range$1(-0.2, 0.2)) * 2.0 * UnityEngine.Mathf.PI / count;
                                            velocities[i] = new pc.Vec3( Math.cos(angle), Math.sin(angle), 0.0 ).clone().scale( UnityEngine.Random.Range$1(90.0, 165.0) ).add( pc.Vec3.UP.clone().clone().scale( 90.0 ) );
                                        }
                                        time = 0.0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( time < 1.4 ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 5;
                                    continue;
                                }
                                case 2: {
                                    opacity = 1.0 - pc.math.smoothstep(0.0, 1.0, (time - fadeStart) / fadeDuration);
                                        for (var i1 = 0; i1 < count; i1 = (i1 + 1) | 0) {
                                            rect = stars[i1].rectTransform;
                                            rect.localPosition = velocities[i1].$clone().clone().scale( time ).add( pc.Vec3.DOWN.clone().clone().scale( (190.0 * time * time) ) );
                                            rect.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (0.8 + 0.2 * Math.cos(12.0 * time + i1)) );
                                            if (time > fadeStart) {
                                                color = colors[i1].$clone();
                                                color.a *= opacity;
                                                stars[i1].color = color.$clone();
                                            }
                                        }
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    $step = 4;
                                    continue;
                                }
                                case 4: {
                                    time += UnityEngine.Time.deltaTime;
                                    $step = 1;
                                    continue;
                                }
                                case 5: {
                                    UnityEngine.MonoBehaviour.Destroy(burst.gameObject);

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
            /*GameController.Sparkle end.*/

            /*GameController.ShowLevelTwo start.*/
            ShowLevelTwo: function () {
if ( TRACE ) { TRACE( "GameController#ShowLevelTwo", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    scale,
                    duration,
                    time,
                    pulse,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    scale = this.xpBar.localScale.$clone();
                                        this.levelTwoLabel.gameObject.SetActive(true);
                                        duration = 0.45;
                                        time = 0.0;
                                        $step = 1;
                                        continue;
                                }
                                case 1: {
                                    if ( time < duration ) {
                                            $step = 2;
                                            continue;
                                        }
                                    $step = 5;
                                    continue;
                                }
                                case 2: {
                                    pulse = Math.sin(UnityEngine.Mathf.PI * time / duration);
                                        this.xpBar.localScale = scale.$clone().clone().scale( (1.0 + 0.2 * pulse) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    $step = 4;
                                    continue;
                                }
                                case 4: {
                                    time += UnityEngine.Time.deltaTime;
                                    $step = 1;
                                    continue;
                                }
                                case 5: {
                                    this.xpBar.localScale = scale.$clone();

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
            /*GameController.ShowLevelTwo end.*/

            /*GameController.CompletionSparkles start.*/
            CompletionSparkles: function () {
if ( TRACE ) { TRACE( "GameController#CompletionSparkles", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    count,
                    glint,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    this.StartCoroutine$1(this.ShowLevelTwo());
                                        this.buildCompleteSound.Play();
                                        count = 16;
                                        for (var i = 0; i < count; i = (i + 1) | 0) {
                                            glint = UnityEngine.Object.Instantiate$1(UnityEngine.UI.Image, this.sparkleTemplate, this.build.rectTransform, false).rectTransform;
                                            glint.gameObject.SetActive(true);
                                            this.StartCoroutine$1(this.TwinkleAroundBuild(glint));
                                        }

                                        $enumerator.current = new UnityEngine.WaitForSeconds(1.35);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    this.nextBuildButton.gameObject.SetActive(true);
                                        this.StartCoroutine$1(this.Pulse(this.nextBuildButton.transform));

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
            /*GameController.CompletionSparkles end.*/

            /*GameController.TwinkleAroundBuild start.*/
            TwinkleAroundBuild: function (glint) {
if ( TRACE ) { TRACE( "GameController#TwinkleAroundBuild", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    initialPhase,
                    anchor,
                    size,
                    duration,
                    time,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    initialPhase = UnityEngine.Random.Range$1(0.0, 0.85);
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( UnityEngine.Component.op_Inequality(glint, null) ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 9;
                                        continue;
                                }
                                case 2: {
                                    anchor = new pc.Vec2( UnityEngine.Random.Range$1(-0.04, 1.04), UnityEngine.Random.Range$1(-0.04, 1.04) );
                                        glint.anchorMin = (glint.anchorMax = anchor.$clone(), anchor.$clone());
                                        glint.anchoredPosition = pc.Vec2.ZERO.clone();
                                        glint.localRotation = new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, UnityEngine.Random.Range$1(35.0, 55.0) );
                                        size = UnityEngine.Random.Range$1(0.55, 1.2);
                                        duration = UnityEngine.Random.Range$1(0.55, 1.35);
                                        time = initialPhase * duration;
                                        $step = 3;
                                        continue;
                                }
                                case 3: {
                                    if ( time < duration ) {
                                            $step = 4;
                                            continue;
                                        }
                                    $step = 7;
                                    continue;
                                }
                                case 4: {
                                    glint.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (size * Math.sin(UnityEngine.Mathf.PI * time / duration)) );
                                        $enumerator.current = null;
                                        $step = 5;
                                        return true;
                                }
                                case 5: {
                                    $step = 6;
                                    continue;
                                }
                                case 6: {
                                    time += UnityEngine.Time.deltaTime;
                                    $step = 3;
                                    continue;
                                }
                                case 7: {
                                    initialPhase = 0.0;
                                        glint.localScale = pc.Vec3.ZERO.clone();
                                        $enumerator.current = new UnityEngine.WaitForSeconds(UnityEngine.Random.Range$1(0.06, 0.45));
                                        $step = 8;
                                        return true;
                                }
                                case 8: {
                                    
                                        $step = 1;
                                        continue;
                                }
                                case 9: {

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
            /*GameController.TwinkleAroundBuild end.*/

            /*GameController.Pulse start.*/
            Pulse: function (target) {
if ( TRACE ) { TRACE( "GameController#Pulse", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    restScale,
                    period,
                    elapsed,
                    pulse,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    restScale = target.localScale.$clone();
                                        period = 1.2;
                                        elapsed = 0.0;
                                    $step = 1;
                                    continue;
                                }
                                case 1: {
                                    if ( target.gameObject.activeInHierarchy ) {
                                            $step = 2;
                                            continue;
                                        } 
                                        $step = 4;
                                        continue;
                                }
                                case 2: {
                                    pulse = 0.5 - 0.5 * Math.cos(elapsed * 2.0 * UnityEngine.Mathf.PI / period);
                                        target.localScale = restScale.$clone().clone().scale( (1.0 + 0.1 * pulse) );
                                        $enumerator.current = null;
                                        $step = 3;
                                        return true;
                                }
                                case 3: {
                                    elapsed = (elapsed + UnityEngine.Time.unscaledDeltaTime) % period;

                                        $step = 1;
                                        continue;
                                }
                                case 4: {
                                    target.localScale = restScale.$clone();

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
            /*GameController.Pulse end.*/

            /*GameController.OnDestroy start.*/
            OnDestroy: function () {
if ( TRACE ) { TRACE( "GameController#OnDestroy", this ); }

                if (this.reveal != null) {
                    UnityEngine.Object.Destroy(this.reveal);
                }
                if (this.xpMaterial != null) {
                    UnityEngine.Object.Destroy(this.xpMaterial);
                }
            },
            /*GameController.OnDestroy end.*/


        }
    });
    /*GameController end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    Bridge.define("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", {
        inherits: [UnityEngine.MonoBehaviour]
    });
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*LayoutController start.*/
    Bridge.define("LayoutController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            content: null,
            UIPor: null,
            UILand: null,
            oldRatio: 0
        },
        methods: {
            /*LayoutController.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "LayoutController#Start", this ); }

                this.Fit();
            },
            /*LayoutController.Start end.*/

            /*LayoutController.Update start.*/
            Update: function () {
if ( TRACE ) { TRACE( "LayoutController#Update", this ); }

                this.Fit();
            },
            /*LayoutController.Update end.*/

            /*LayoutController.Fit start.*/
            Fit: function () {
if ( TRACE ) { TRACE( "LayoutController#Fit", this ); }

                var ratio = UnityEngine.Screen.width / UnityEngine.Screen.height;
                if (ratio === this.oldRatio) {
                    return;
                }
                this.oldRatio = ratio;
                if (ratio < 0.9) {
                    this.UIPor.ForEach(function (g) {
                        g.SetActive(true);
                    });
                    this.UILand.ForEach(function (g) {
                        g.SetActive(false);
                    });
                    this.content.localScale = new pc.Vec3( 1, 1, 1 );
                } else {
                    this.UIPor.ForEach(function (g) {
                        g.SetActive(false);
                    });
                    this.UILand.ForEach(function (g) {
                        g.SetActive(true);
                    });
                    this.content.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( 1.2 );
                }
            },
            /*LayoutController.Fit end.*/


        }
    });
    /*LayoutController end.*/

    /*LunaController start.*/
    Bridge.define("LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            LimitTimePlay: false,
            TimePlay: 0,
            CompleteCount: 0,
            CountPlay: 0,
            BGM: null,
            BGMVolume: 0,
            bgmSource: null,
            BGTexture: null,
            BuildTexture: null,
            ShadowColor: null,
            LogoTexture: null,
            BGImage: null,
            logoImage: null,
            shadowImage: null,
            buildImage: null,
            endCard: null,
            CTA: null,
            blockClickCount: 0
        },
        ctors: {
            init: function () {
if ( TRACE ) { TRACE( "LunaController#init", this ); }

                this.ShadowColor = new UnityEngine.Color();
                this.CompleteCount = 8;
                this.BGMVolume = 0.5;
            }
        },
        methods: {
            /*LunaController.RegisterBlockClick start.*/
            RegisterBlockClick: function () {
if ( TRACE ) { TRACE( "LunaController#RegisterBlockClick", this ); }

                this.blockClickCount = (this.blockClickCount + 1) | 0;
                if (this.blockClickCount >= this.CountPlay) {
                    this.ShowEndCard();
                }
            },
            /*LunaController.RegisterBlockClick end.*/

            /*LunaController.Awake start.*/
            Awake: function () {
if ( TRACE ) { TRACE( "LunaController#Awake", this ); }

                this.BGImage.texture = this.BGTexture;
                this.shadowImage.texture = this.BuildTexture;
                this.shadowImage.color = this.ShadowColor.$clone();
                this.buildImage.texture = this.BuildTexture;
                this.logoImage.ForEach(Bridge.fn.bind(this, function (img) {
                    img.texture = this.LogoTexture;
                }));
                this.CTA.ForEach(Bridge.fn.bind(this, function (b) {
                    b.onClick.AddListener(Bridge.fn.cacheBind(this, this.ClickCTA));
                }));
            },
            /*LunaController.Awake end.*/

            /*LunaController.Start start.*/
            Start: function () {
if ( TRACE ) { TRACE( "LunaController#Start", this ); }

                this.bgmSource.clip = this.BGM;
                this.bgmSource.volume = Math.max(0, Math.min(1, this.BGMVolume));
                this.bgmSource.Play();
                this.StartCoroutine$1(this.EndGame());
                if (this.CountPlay <= 0) {
                    this.ShowEndCard();
                }
            },
            /*LunaController.Start end.*/

            /*LunaController.ClickCTA start.*/
            ClickCTA: function () {
if ( TRACE ) { TRACE( "LunaController#ClickCTA", this ); }

                Luna.Unity.Playable.InstallFullGame();
            },
            /*LunaController.ClickCTA end.*/

            /*LunaController.ShowEndCard start.*/
            ShowEndCard: function () {
if ( TRACE ) { TRACE( "LunaController#ShowEndCard", this ); }

                this.endCard.SetActive(true);
            },
            /*LunaController.ShowEndCard end.*/

            /*LunaController.EndGame start.*/
            EndGame: function () {
if ( TRACE ) { TRACE( "LunaController#EndGame", this ); }

                var $step = 0,
                    $jumpFromFinally,
                    $returnValue,
                    $async_e;

                var $enumerator = new Bridge.GeneratorEnumerator(Bridge.fn.bind(this, function () {
                    try {
                        for (;;) {
                            switch ($step) {
                                case 0: {
                                    $enumerator.current = new UnityEngine.WaitForSeconds(this.TimePlay);
                                        $step = 1;
                                        return true;
                                }
                                case 1: {
                                    Luna.Unity.LifeCycle.GameEnded();
                                        if (this.LimitTimePlay) {
                                            this.ShowEndCard();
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
            /*LunaController.EndGame end.*/


        }
    });
    /*LunaController end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","UnityEngine.EventSystems","UnityEngine","System.Collections","UnityEngine.UI","System.Collections.Generic"];

    /*BlockButtonPress start.*/
    $m("BlockButtonPress", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"eventData","pt":$n[1].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[1].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"eventData","pt":$n[1].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[1].PointerEventData]},{"a":2,"n":"PickBlockSprite","t":8,"sn":"PickBlockSprite","rt":$n[2].Sprite},{"a":1,"n":"Release","t":8,"sn":"Release","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"blockIcons","t":4,"rt":System.Array.type(UnityEngine.UI.Image),"sn":"blockIcons"},{"a":1,"n":"held","t":4,"rt":$n[0].Boolean,"sn":"held","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"pointerId","t":4,"rt":$n[0].Int32,"sn":"pointerId","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"restScale","t":4,"rt":$n[2].Vector3,"sn":"restScale"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"visual","t":4,"rt":$n[2].RectTransform,"sn":"visual"},{"a":2,"n":"HoldChanged","t":2,"ad":{"a":2,"n":"add_HoldChanged","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"addHoldChanged","rt":$n[0].Void,"p":[Function]},"r":{"a":2,"n":"remove_HoldChanged","t":8,"pi":[{"n":"value","pt":Function,"ps":0}],"sn":"removeHoldChanged","rt":$n[0].Void,"p":[Function]}}]}; }, $n);
    /*BlockButtonPress end.*/

    /*BlockTapGuide start.*/
    $m("BlockTapGuide", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"MoveTime","is":true,"t":4,"rt":$n[0].Single,"sn":"MoveTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"TapTime","is":true,"t":4,"rt":$n[0].Single,"sn":"TapTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"WaitTime","is":true,"t":4,"rt":$n[0].Single,"sn":"WaitTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hand","t":4,"rt":$n[2].RectTransform,"sn":"hand"},{"a":1,"n":"index","t":4,"rt":$n[0].Int32,"sn":"index","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"landscapeBlocks","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"landscapeBlocks"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"portraitBlocks","t":4,"rt":System.Array.type(UnityEngine.RectTransform),"sn":"portraitBlocks"},{"a":1,"n":"restScale","t":4,"rt":$n[2].Vector3,"sn":"restScale"}]}; }, $n);
    /*BlockTapGuide end.*/

    /*GameController start.*/
    $m("GameController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"CompletionSparkles","t":8,"sn":"CompletionSparkles","rt":$n[3].IEnumerator},{"a":1,"n":"FlyBlock","t":8,"pi":[{"n":"origin","pt":$n[2].Vector3,"ps":0},{"n":"sprite","pt":$n[2].Sprite,"ps":1},{"n":"target","pt":$n[2].Vector2,"ps":2},{"n":"delay","pt":$n[0].Single,"ps":3},{"n":"landed","pt":Function,"ps":4}],"sn":"FlyBlock","rt":$n[3].IEnumerator,"p":[$n[2].Vector3,$n[2].Sprite,$n[2].Vector2,$n[0].Single,Function]},{"a":1,"n":"ImpactPosition","t":8,"pi":[{"n":"target","pt":$n[2].Vector2,"ps":0}],"sn":"ImpactPosition","rt":$n[2].Vector3,"p":[$n[2].Vector2]},{"a":1,"n":"Launch","t":8,"pi":[{"n":"source","pt":$n[4].Button,"ps":0},{"n":"press","pt":BlockButtonPress,"ps":1}],"sn":"Launch","rt":$n[0].Void,"p":[$n[4].Button,BlockButtonPress]},{"a":1,"n":"OnBlockHoldChanged","t":8,"pi":[{"n":"held","pt":$n[0].Boolean,"ps":0}],"sn":"OnBlockHoldChanged","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":1,"n":"Pulse","t":8,"pi":[{"n":"target","pt":$n[2].Transform,"ps":0}],"sn":"Pulse","rt":$n[3].IEnumerator,"p":[$n[2].Transform]},{"a":1,"n":"ResetGuideTimer","t":8,"sn":"ResetGuideTimer","rt":$n[0].Void},{"a":1,"n":"SetBuildProgress","t":8,"pi":[{"n":"value","pt":$n[0].Single,"ps":0}],"sn":"SetBuildProgress","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"SetGuideVisible","t":8,"pi":[{"n":"visible","pt":$n[0].Boolean,"ps":0}],"sn":"SetGuideVisible","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"ShowLevelTwo","t":8,"sn":"ShowLevelTwo","rt":$n[3].IEnumerator},{"a":1,"n":"ShowXpGain","t":8,"pi":[{"n":"hundredths","pt":$n[0].Int32,"ps":0}],"sn":"ShowXpGain","rt":$n[3].IEnumerator,"p":[$n[0].Int32]},{"a":1,"n":"Sparkle","t":8,"pi":[{"n":"position","pt":$n[2].Vector3,"ps":0}],"sn":"Sparkle","rt":$n[3].IEnumerator,"p":[$n[2].Vector3]},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"TotalXpHundredths","t":8,"pi":[{"n":"completed","pt":$n[0].Int32,"ps":0}],"sn":"TotalXpHundredths","rt":$n[0].Int32,"p":[$n[0].Int32],"box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"TwinkleAroundBuild","t":8,"pi":[{"n":"glint","pt":$n[2].RectTransform,"ps":0}],"sn":"TwinkleAroundBuild","rt":$n[3].IEnumerator,"p":[$n[2].RectTransform]},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"GuideIdleDelay","is":true,"t":4,"rt":$n[0].Single,"sn":"GuideIdleDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"blockButtons","t":4,"rt":System.Array.type(UnityEngine.UI.Button),"sn":"blockButtons"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"blockReceivedSound","t":4,"rt":$n[2].AudioSource,"sn":"blockReceivedSound"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"blockTemplate","t":4,"rt":$n[4].Image,"sn":"blockTemplate"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"build","t":4,"rt":$n[4].RawImage,"sn":"build"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"buildCompleteSound","t":4,"rt":$n[2].AudioSource,"sn":"buildCompleteSound"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"buttonClickSound","t":4,"rt":$n[2].AudioSource,"sn":"buttonClickSound"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"clickSoundButtons","t":4,"rt":System.Array.type(UnityEngine.UI.Button),"sn":"clickSoundButtons"},{"a":1,"n":"delivered","t":4,"rt":$n[0].Int32,"sn":"delivered","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"effectLayer","t":4,"rt":$n[2].RectTransform,"sn":"effectLayer"},{"a":1,"n":"heldBlocks","t":4,"rt":$n[0].Int32,"sn":"heldBlocks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"impactBurstTemplate","t":4,"rt":$n[2].RectTransform,"sn":"impactBurstTemplate"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"impactDotTemplate","t":4,"rt":$n[4].Image,"sn":"impactDotTemplate"},{"a":1,"n":"launched","t":4,"rt":$n[0].Int32,"sn":"launched","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"levelTwoLabel","t":4,"rt":$n[4].Text,"sn":"levelTwoLabel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"nextBuildButton","t":4,"rt":$n[4].Button,"sn":"nextBuildButton"},{"a":1,"n":"progress","t":4,"rt":$n[0].Single,"sn":"progress","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"requiredClicks","t":4,"rt":$n[0].Int32,"sn":"requiredClicks","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"reveal","t":4,"rt":$n[2].Material,"sn":"reveal"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"settings","t":4,"rt":LunaController,"sn":"settings"},{"a":1,"n":"showGuideAt","t":4,"rt":$n[0].Single,"sn":"showGuideAt","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"sparkleTemplate","t":4,"rt":$n[4].Image,"sn":"sparkleTemplate"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"tapGuide","t":4,"rt":BlockTapGuide,"sn":"tapGuide"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"tapToBuildPrompt","t":4,"rt":$n[2].RectTransform,"sn":"tapToBuildPrompt"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"xpBar","t":4,"rt":$n[2].RectTransform,"sn":"xpBar"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"xpFill","t":4,"rt":$n[4].Image,"sn":"xpFill"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"xpGainTemplate","t":4,"rt":$n[4].Text,"sn":"xpGainTemplate"},{"a":1,"n":"xpMaterial","t":4,"rt":$n[2].Material,"sn":"xpMaterial"}]}; }, $n);
    /*GameController end.*/

    /*LayoutController start.*/
    $m("LayoutController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Fit","t":8,"sn":"Fit","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"UILand","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"UILand"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"UIPor","t":4,"rt":$n[5].List$1(UnityEngine.GameObject),"sn":"UIPor"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"content","t":4,"rt":$n[2].RectTransform,"sn":"content"},{"a":1,"n":"oldRatio","t":4,"rt":$n[0].Single,"sn":"oldRatio","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*LayoutController end.*/

    /*LunaController start.*/
    $m("LunaController", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"ClickCTA","t":8,"sn":"ClickCTA","rt":$n[0].Void},{"a":1,"n":"EndGame","t":8,"sn":"EndGame","rt":$n[3].IEnumerator},{"a":2,"n":"RegisterBlockClick","t":8,"sn":"RegisterBlockClick","rt":$n[0].Void},{"a":1,"n":"ShowEndCard","t":8,"sn":"ShowEndCard","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"BGImage","t":4,"rt":$n[4].RawImage,"sn":"BGImage"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("BGM", 0, null)],"a":2,"n":"BGM","t":4,"rt":$n[2].AudioClip,"sn":"BGM"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("BGM Volume", -1, null, false, null),new UnityEngine.RangeAttribute(0.0, 1.0)],"a":2,"n":"BGMVolume","t":4,"rt":$n[0].Single,"sn":"BGMVolume","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("BG Image (1920x1080)", 0, null)],"a":2,"n":"BGTexture","t":4,"rt":$n[2].Texture,"sn":"BGTexture"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Build Image (700x700)", 0, null)],"a":2,"n":"BuildTexture","t":4,"rt":$n[2].Texture,"sn":"BuildTexture"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"CTA","t":4,"rt":$n[5].List$1(UnityEngine.UI.Button),"sn":"CTA"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Complete Count", -1, null, false, null)],"a":2,"n":"CompleteCount","t":4,"rt":$n[0].Int32,"sn":"CompleteCount","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Count Play", -1, null, false, null)],"a":2,"n":"CountPlay","t":4,"rt":$n[0].Int32,"sn":"CountPlay","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Limit Time Play?", -1, null, false, null)],"a":2,"n":"LimitTimePlay","t":4,"rt":$n[0].Boolean,"sn":"LimitTimePlay","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("Logo Image (300x180)", 0, null)],"a":2,"n":"LogoTexture","t":4,"rt":$n[2].Texture,"sn":"LogoTexture"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Shadow Color", -1, null, false, null)],"a":2,"n":"ShadowColor","t":4,"rt":$n[2].Color,"sn":"ShadowColor"},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("Time Play", -1, null, false, null)],"a":2,"n":"TimePlay","t":4,"rt":$n[0].Single,"sn":"TimePlay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"bgmSource","t":4,"rt":$n[2].AudioSource,"sn":"bgmSource"},{"a":1,"n":"blockClickCount","t":4,"rt":$n[0].Int32,"sn":"blockClickCount","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"buildImage","t":4,"rt":$n[4].RawImage,"sn":"buildImage"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endCard","t":4,"rt":$n[2].GameObject,"sn":"endCard"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"logoImage","t":4,"rt":$n[5].List$1(UnityEngine.UI.RawImage),"sn":"logoImage"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"shadowImage","t":4,"rt":$n[4].RawImage,"sn":"shadowImage"}]}; }, $n);
    /*LunaController end.*/

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    }});
