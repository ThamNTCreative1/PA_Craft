/**
 * @version 1.0.9820.29357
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

    /*RapidFire.LunaController start.*/
    Bridge.define("RapidFire.LunaController", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            time: 0,
            BGM: null,
            game: null,
            transparentCTA: null,
            elapsed: 0,
            started: false,
            clicked: false,
            CTAReady: false
        },
        ctors: {
            init: function () {
                this.time = 30.0;
            }
        },
        methods: {
            /*RapidFire.LunaController.Awake start.*/
            Awake: function () {
                if (UnityEngine.GameObject.op_Inequality(this.transparentCTA, null)) {
                    this.transparentCTA.SetActive(false);
                }
            },
            /*RapidFire.LunaController.Awake end.*/

            /*RapidFire.LunaController.BeginGameplay start.*/
            BeginGameplay: function () {
                if (this.started) {
                    return;
                }
                this.started = true;
                this.elapsed = 0.0;
            },
            /*RapidFire.LunaController.BeginGameplay end.*/

            /*RapidFire.LunaController.Update start.*/
            Update: function () {
                if (!this.started || this.CTAReady || UnityEngine.MonoBehaviour.op_Equality(this.game, null) || this.game.Finished || this.time <= 0.0) {
                    return;
                }
                this.elapsed += UnityEngine.Time.deltaTime;
                if (this.elapsed < this.time) {
                    return;
                }
                this.CTAReady = true;
                this.game.StopFire();
                if (UnityEngine.GameObject.op_Inequality(this.transparentCTA, null)) {
                    this.transparentCTA.SetActive(true);
                }
            },
            /*RapidFire.LunaController.Update end.*/

            /*RapidFire.LunaController.ClickTimedCTA start.*/
            ClickTimedCTA: function () {
                if (!this.CTAReady || this.clicked || UnityEngine.MonoBehaviour.op_Equality(this.game, null)) {
                    return;
                }
                this.clicked = true;
                this.game.EndFromCTA();
                if (UnityEngine.GameObject.op_Inequality(this.transparentCTA, null)) {
                    this.transparentCTA.SetActive(false);
                }
                this.game.Install();
            },
            /*RapidFire.LunaController.ClickTimedCTA end.*/


        }
    });
    /*RapidFire.LunaController end.*/

    /*RapidFire.RapidFireCanvasFit start.*/
    Bridge.define("RapidFire.RapidFireCanvasFit", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            renderCamera: null,
            weaponMount: null,
            canvas: null
        },
        methods: {
            /*RapidFire.RapidFireCanvasFit.OnEnable start.*/
            OnEnable: function () {
                this.canvas = this.GetComponent(UnityEngine.Canvas);
            },
            /*RapidFire.RapidFireCanvasFit.OnEnable end.*/

            /*RapidFire.RapidFireCanvasFit.LateUpdate start.*/
            LateUpdate: function () {
                if (UnityEngine.Application.isPlaying && UnityEngine.Component.op_Inequality(this.renderCamera, null)) {
                    this.FitWeapon(this.renderCamera.aspect);
                }
            },
            /*RapidFire.RapidFireCanvasFit.LateUpdate end.*/

            /*RapidFire.RapidFireCanvasFit.FitCapture start.*/
            FitCapture: function (width, height) {
                if (height <= 0 || width <= 0) {
                    return;
                }
                if (UnityEngine.Component.op_Inequality(this.canvas, null)) {
                    this.canvas.scaleFactor = Math.sqrt((width / 1080.0) * (height / 1920.0));
                }
                this.FitWeapon(width / height);
            },
            /*RapidFire.RapidFireCanvasFit.FitCapture end.*/

            /*RapidFire.RapidFireCanvasFit.FitWeapon start.*/
            FitWeapon: function (aspect) {
                if (UnityEngine.Component.op_Equality(this.weaponMount, null)) {
                    return;
                }
                var position = this.weaponMount.localPosition.$clone();
                var x = Math.max(0.17, Math.min(aspect * 0.42, 0.62));
                if (Math.abs(x - position.x) < 0.0001) {
                    return;
                }
                position.x = x;
                this.weaponMount.localPosition = position.$clone();
            },
            /*RapidFire.RapidFireCanvasFit.FitWeapon end.*/


        }
    });
    /*RapidFire.RapidFireCanvasFit end.*/

    /*RapidFire.RapidFireEndCardMotion start.*/
    Bridge.define("RapidFire.RapidFireEndCardMotion", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            panel: null,
            playButton: null,
            elapsed: 0,
            buttonRestScale: null,
            cachedScale: false
        },
        ctors: {
            init: function () {
                this.buttonRestScale = new UnityEngine.Vector3();
            }
        },
        methods: {
            /*RapidFire.RapidFireEndCardMotion.OnEnable start.*/
            OnEnable: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.playButton, null) && !this.cachedScale) {
                    this.buttonRestScale = this.playButton.transform.localScale.$clone();
                    this.cachedScale = true;
                }
                this.elapsed = 0.0;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.panel, null)) {
                    this.panel.alpha = 0.0;
                    this.panel.interactable = false;
                }
            },
            /*RapidFire.RapidFireEndCardMotion.OnEnable end.*/

            /*RapidFire.RapidFireEndCardMotion.Update start.*/
            Update: function () {
                this.elapsed += UnityEngine.Time.unscaledDeltaTime;
                var t = Math.max(0, Math.min(1, this.elapsed / 0.45));
                this.panel.alpha = t * t * (3.0 - 2.0 * t);
                this.panel.interactable = this.elapsed >= 0.3;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.playButton, null)) {
                    this.playButton.alpha = 1.0;
                    var pulse = 1.0 + 0.045 * Math.sin(UnityEngine.Mathf.Max(0.0, this.elapsed - 0.45) * UnityEngine.Mathf.PI * 2.0 / 1.2);
                    this.playButton.transform.localScale = this.buttonRestScale.$clone().clone().scale( pulse );
                }
            },
            /*RapidFire.RapidFireEndCardMotion.Update end.*/

            /*RapidFire.RapidFireEndCardMotion.OnDisable start.*/
            OnDisable: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.panel, null)) {
                    this.panel.alpha = 1.0;
                    this.panel.interactable = true;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.playButton, null)) {
                    this.playButton.alpha = 1.0;
                    if (this.cachedScale) {
                        this.playButton.transform.localScale = this.buttonRestScale.$clone();
                    }
                }
            },
            /*RapidFire.RapidFireEndCardMotion.OnDisable end.*/


        }
    });
    /*RapidFire.RapidFireEndCardMotion end.*/

    /*RapidFire.RapidFireGame start.*/
    Bridge.define("RapidFire.RapidFireGame", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            ammunition: 0,
            shotsPerSecond: 0,
            zombies: null,
            weapon: null,
            muzzleFlash: null,
            shotAudio: null,
            reloadAudio: null,
            backgroundAudio: null,
            lunaController: null,
            audioStarted: false,
            tutorial: null,
            guidedTutorial: null,
            endCard: null,
            ammunitionLabel: null,
            killsLabel: null,
            resultLabel: null,
            aimCamera: null,
            healthFill: null,
            damageOverlay: null,
            waveLabel: null,
            reloadLabel: null,
            reloadHand: null,
            reloadMagazine: null,
            magazineCapacity: 0,
            maximumHealth: 0,
            reloadDuration: 0,
            waveDelay: 0,
            numbers: null,
            results: null,
            ammoText: null,
            weaponRest: null,
            weaponRotation: null,
            handRest: null,
            handRotation: null,
            magazineRest: null,
            remaining: 0,
            magazine: 0,
            kills: 0,
            health: 0,
            cooldown: 0,
            recoil: 0,
            flashTime: 0,
            damageTime: 0,
            reloadTime: 0,
            holding: false,
            finished: false
        },
        props: {
            WaitingForCTA: {
                get: function () {
                    return UnityEngine.MonoBehaviour.op_Inequality(this.lunaController, null) && this.lunaController.CTAReady;
                }
            },
            WaitingForTutorial: {
                get: function () {
                    return UnityEngine.MonoBehaviour.op_Inequality(this.guidedTutorial, null) && !this.guidedTutorial.Completed;
                }
            },
            Remaining: {
                get: function () {
                    return this.remaining;
                }
            },
            Magazine: {
                get: function () {
                    return this.magazine;
                }
            },
            Kills: {
                get: function () {
                    return this.kills;
                }
            },
            Health: {
                get: function () {
                    return this.health;
                }
            },
            Reloading: {
                get: function () {
                    return this.reloadTime >= 0.0;
                }
            },
            Finished: {
                get: function () {
                    return this.finished;
                }
            }
        },
        ctors: {
            init: function () {
                this.weaponRest = new UnityEngine.Vector3();
                this.weaponRotation = new UnityEngine.Quaternion();
                this.handRest = new UnityEngine.Vector3();
                this.handRotation = new UnityEngine.Quaternion();
                this.magazineRest = new UnityEngine.Vector3();
                this.ammunition = 90;
                this.shotsPerSecond = 9.0;
                this.magazineCapacity = 30;
                this.maximumHealth = 100;
                this.reloadDuration = 1.6;
                this.waveDelay = 3.0;
                this.reloadTime = -1.0;
            }
        },
        methods: {
            /*RapidFire.RapidFireGame.Awake start.*/
            Awake: function () {
                if (this.ammunition < 1) {
                    this.ammunition = 90;
                }
                if (this.shotsPerSecond <= 0.0) {
                    this.shotsPerSecond = 9.0;
                }
                if (this.magazineCapacity < 1) {
                    this.magazineCapacity = 30;
                }
                if (this.maximumHealth < 1) {
                    this.maximumHealth = 100;
                }
                if (this.reloadDuration <= 0.0) {
                    this.reloadDuration = 1.6;
                }
                this.remaining = this.ammunition;
                this.magazine = this.remaining < this.magazineCapacity ? this.remaining : this.magazineCapacity;
                this.health = this.maximumHealth;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.healthFill, null)) {
                    this.healthFill.fillAmount = 1.0;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.waveLabel, null)) {
                    this.waveLabel.gameObject.SetActive(false);
                }
                this.numbers = System.Array.init(((this.ammunition + 1) | 0), null, System.String);
                this.results = System.Array.init(((this.ammunition + 1) | 0), null, System.String);
                this.ammoText = System.Array.init(Bridge.Int.mul((((this.magazineCapacity + 1) | 0)), (((this.ammunition + 1) | 0))), null, System.String);
                for (var i = 0; i <= this.ammunition; i = (i + 1) | 0) {
                    this.numbers[i] = Bridge.toString(i);
                    this.results[i] = i + " ZOMBIES  /  " + this.ammunition + " SHOTS";
                    for (var j = 0; j <= this.magazineCapacity; j = (j + 1) | 0) {
                        this.ammoText[((Bridge.Int.mul(j, (((this.ammunition + 1) | 0))) + i) | 0)] = j + "/" + i;
                    }
                }
                if (UnityEngine.Component.op_Inequality(this.weapon, null)) {
                    this.weaponRest = this.weapon.localPosition.$clone();
                    this.weaponRotation = this.weapon.localRotation.$clone();
                }
                if (UnityEngine.Component.op_Inequality(this.reloadHand, null)) {
                    this.handRest = this.reloadHand.localPosition.$clone();
                    this.handRotation = this.reloadHand.localRotation.$clone();
                }
                if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                    this.magazineRest = this.reloadMagazine.localPosition.$clone();
                }
                if (UnityEngine.GameObject.op_Inequality(this.endCard, null)) {
                    this.endCard.SetActive(false);
                }
                if (UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    this.muzzleFlash.SetActive(false);
                }
                if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                    this.reloadMagazine.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.reloadLabel, null)) {
                    this.reloadLabel.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.damageOverlay, null)) {
                    this.damageOverlay.color = new pc.Color( 0, 0, 0, 0 );
                }
                this.RefreshLabels();
            },
            /*RapidFire.RapidFireGame.Awake end.*/

            /*RapidFire.RapidFireGame.Start start.*/
            Start: function () {
                var $t;
                if (this.zombies == null) {
                    return;
                }
                var count = 0;
                $t = Bridge.getEnumerator(this.zombies);
                try {
                    while ($t.moveNext()) {
                        var zombie = $t.Current;
                        if (UnityEngine.MonoBehaviour.op_Equality(zombie, null)) {
                            continue;
                        }
                        zombie.Prepare(this);
                        if (count < 4) {
                            zombie.Spawn();
                        } else {
                            zombie.StopRespawning();
                        }
                        count = (count + 1) | 0;
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
            },
            /*RapidFire.RapidFireGame.Start end.*/

            /*RapidFire.RapidFireGame.ChooseSpawn start.*/
            ChooseSpawn: function (owner) {
                var $t;
                var best = owner.transform.localPosition.$clone();
                var bestSpacing = -1.0;
                for (var attempt = 0; attempt < 16; attempt = (attempt + 1) | 0) {
                    var candidate = new pc.Vec3( UnityEngine.Random.Range$1(-2.8, 2.7), best.y, UnityEngine.Random.Range$1(25.0, 32.0) );
                    var spacing = 10000.0;
                    var sameDepth = false;
                    $t = Bridge.getEnumerator(this.zombies);
                    try {
                        while ($t.moveNext()) {
                            var zombie = $t.Current;
                            if (UnityEngine.MonoBehaviour.op_Equality(zombie, null) || UnityEngine.MonoBehaviour.op_Equality(zombie, owner) || !zombie.IsAlive) {
                                continue;
                            }
                            var offset = candidate.$clone().sub( zombie.transform.localPosition );
                            spacing = UnityEngine.Mathf.Min(spacing, offset.lengthSq());
                            if (Math.abs(offset.z) < 0.8) {
                                sameDepth = true;
                            }
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                    if (spacing > bestSpacing) {
                        best = candidate.$clone();
                        bestSpacing = spacing;
                    }
                    if (spacing >= 2.56 && !sameDepth) {
                        return candidate.$clone();
                    }
                }
                return best.$clone();
            },
            /*RapidFire.RapidFireGame.ChooseSpawn end.*/

            /*RapidFire.RapidFireGame.BeginFire start.*/
            BeginFire: function () {
                this.TryBeginFire();
            },
            /*RapidFire.RapidFireGame.BeginFire end.*/

            /*RapidFire.RapidFireGame.TryBeginFire start.*/
            TryBeginFire: function () {
                if (this.holding || this.finished || this.WaitingForCTA || this.remaining === 0) {
                    return false;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.guidedTutorial, null) && !this.guidedTutorial.AcceptFire()) {
                    return false;
                }
                this.StartAudio();
                this.holding = true;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.lunaController, null)) {
                    this.lunaController.BeginGameplay();
                }
                if (UnityEngine.GameObject.op_Inequality(this.tutorial, null)) {
                    this.tutorial.SetActive(false);
                }
                if (this.cooldown <= 0.0 && !this.Reloading) {
                    this.cooldown = 0.0;
                    this.Shoot();
                }
                return true;
            },
            /*RapidFire.RapidFireGame.TryBeginFire end.*/

            /*RapidFire.RapidFireGame.StartAudio start.*/
            StartAudio: function () {
                if (this.finished || this.audioStarted) {
                    return;
                }
                this.audioStarted = true;
                if (UnityEngine.Component.op_Inequality(this.backgroundAudio, null)) {
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.lunaController, null)) {
                        this.backgroundAudio.clip = this.lunaController.BGM;
                    }
                    if (this.backgroundAudio.clip != null) {
                        this.backgroundAudio.Play();
                    }
                }
            },
            /*RapidFire.RapidFireGame.StartAudio end.*/

            /*RapidFire.RapidFireGame.StopFire start.*/
            StopFire: function () {
                this.holding = false;
            },
            /*RapidFire.RapidFireGame.StopFire end.*/

            /*RapidFire.RapidFireGame.OnDisable start.*/
            OnDisable: function () {
                this.StopFire();
            },
            /*RapidFire.RapidFireGame.OnDisable end.*/

            /*RapidFire.RapidFireGame.OnApplicationFocus start.*/
            OnApplicationFocus: function (focused) {
                if (!focused) {
                    this.StopFire();
                }
            },
            /*RapidFire.RapidFireGame.OnApplicationFocus end.*/

            /*RapidFire.RapidFireGame.OnApplicationPause start.*/
            OnApplicationPause: function (paused) {
                if (paused) {
                    this.StopFire();
                }
            },
            /*RapidFire.RapidFireGame.OnApplicationPause end.*/

            /*RapidFire.RapidFireGame.Update start.*/
            Update: function () {
                var dt = UnityEngine.Mathf.Min(UnityEngine.Time.deltaTime, 0.05);
                if (this.holding && !this.Reloading) {
                    this.cooldown -= UnityEngine.Time.deltaTime;
                } else {
                    this.cooldown = UnityEngine.Mathf.Max(0.0, this.cooldown - UnityEngine.Time.deltaTime);
                }
                this.recoil = UnityEngine.Mathf.MoveTowards(this.recoil, 0.0, dt * 8.0);
                if (this.damageTime > 0.0) {
                    this.damageTime = UnityEngine.Mathf.Max(0.0, this.damageTime - dt);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.damageOverlay, null)) {
                    this.damageOverlay.color = new pc.Color( 1.0, 1.0, 1.0, Math.max(0, Math.min(1, this.damageTime / 0.35)) * 0.85 );
                }
                if (this.flashTime > 0.0) {
                    this.flashTime -= dt;
                    if (this.flashTime <= 0.0 && UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                        this.muzzleFlash.SetActive(false);
                    }
                }
                if (this.finished || this.WaitingForCTA) {
                    return;
                }
                this.UpdateWeapon(dt);
                if (this.holding && this.cooldown <= 0.0 && !this.Reloading) {
                    this.Shoot();
                }
            },
            /*RapidFire.RapidFireGame.Update end.*/

            /*RapidFire.RapidFireGame.UpdateWeapon start.*/
            UpdateWeapon: function (dt) {
                var reloadPose = 0.0;
                if (this.Reloading) {
                    this.reloadTime += dt;
                    reloadPose = Math.sin(Math.max(0, Math.min(1, this.reloadTime / this.reloadDuration)) * UnityEngine.Mathf.PI);
                    if (this.reloadTime >= this.reloadDuration) {
                        this.magazine = this.remaining < this.magazineCapacity ? this.remaining : this.magazineCapacity;
                        this.reloadTime = -1.0;
                        reloadPose = 0.0;
                        if (UnityEngine.MonoBehaviour.op_Inequality(this.reloadLabel, null)) {
                            this.reloadLabel.gameObject.SetActive(false);
                        }
                        if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                            this.reloadMagazine.gameObject.SetActive(false);
                        }
                        this.RefreshLabels();
                    }
                }
                if (UnityEngine.Component.op_Inequality(this.weapon, null)) {
                    this.weapon.localPosition = this.weaponRest.$clone().add( new pc.Vec3( 0, 0, -1 ).clone().scale( this.recoil ).clone().scale( 0.055 ) ).add( pc.Vec3.DOWN.clone().clone().scale( reloadPose ).clone().scale( 0.1 ) );
                    this.weapon.localRotation = this.weaponRotation.clone().mul( new pc.Quat().setFromEulerAngles_Unity( -this.recoil * 4.0 + reloadPose * 12.0, reloadPose * -12.0, reloadPose * 28.0 ) );
                }
                if (UnityEngine.Component.op_Inequality(this.reloadHand, null)) {
                    this.reloadHand.localPosition = this.handRest.$clone().add( new pc.Vec3( -0.04, -0.3, -0.12 ).clone().scale( reloadPose ) );
                    this.reloadHand.localRotation = this.handRotation.clone().mul( new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, reloadPose * -22.0 ) );
                }
                if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                    this.reloadMagazine.localPosition = this.magazineRest.$clone().add( pc.Vec3.DOWN.clone().clone().scale( reloadPose ).clone().scale( 0.22 ) );
                }
            },
            /*RapidFire.RapidFireGame.UpdateWeapon end.*/

            /*RapidFire.RapidFireGame.Reload start.*/
            Reload: function () {
                if (this.finished || this.WaitingForCTA || this.Reloading || this.remaining <= this.magazine || this.magazine >= this.magazineCapacity) {
                    return;
                }
                this.StartAudio();
                this.reloadTime = 0.0;
                if (UnityEngine.Component.op_Inequality(this.reloadAudio, null)) {
                    this.reloadAudio.Play();
                }
                if (UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    this.muzzleFlash.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.reloadLabel, null)) {
                    this.reloadLabel.gameObject.SetActive(true);
                }
                if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                    this.reloadMagazine.gameObject.SetActive(true);
                }
            },
            /*RapidFire.RapidFireGame.Reload end.*/

            /*RapidFire.RapidFireGame.Shoot start.*/
            Shoot: function () {
                if (this.remaining <= 0) {
                    return;
                }
                if (this.magazine === 0) {
                    this.Reload();
                    return;
                }
                this.remaining = (this.remaining - 1) | 0;
                this.magazine = (this.magazine - 1) | 0;
                this.cooldown = UnityEngine.Mathf.Max(this.cooldown, -1.0 / this.shotsPerSecond) + 1.0 / this.shotsPerSecond;
                this.recoil = 1.0;
                this.flashTime = 0.055;
                if (UnityEngine.Component.op_Inequality(this.shotAudio, null) && this.shotAudio.clip != null) {
                    this.shotAudio.PlayOneShot(this.shotAudio.clip);
                }
                if (UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    this.muzzleFlash.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( 0.0, 0.0, (this.remaining % 6) * 30.0 );
                    this.muzzleFlash.SetActive(true);
                }
                var hit = { v : new UnityEngine.RaycastHit() };
                if (UnityEngine.Component.op_Inequality(this.aimCamera, null) && UnityEngine.Physics.Raycast$1(this.aimCamera.ViewportPointToRay(new pc.Vec3( 0.5, 0.5, 0.0 )), hit, 150.0)) {
                    var target = hit.v.collider.GetComponentInParent(RapidFire.RapidFireZombie);
                    if (UnityEngine.MonoBehaviour.op_Inequality(target, null) && target.IsAlive) {
                        target.Hit();
                        this.kills = (this.kills + 1) | 0;
                    }
                }
                this.RefreshLabels();
                if (this.remaining === 0) {
                    this.holding = false;
                } else if (this.magazine === 0) {
                    this.Reload();
                }
            },
            /*RapidFire.RapidFireGame.Shoot end.*/

            /*RapidFire.RapidFireGame.TakeDamage start.*/
            TakeDamage: function (damage) {
                if (this.finished || this.WaitingForTutorial || this.WaitingForCTA || damage <= 0) {
                    return;
                }
                this.health = (this.health - damage) | 0;
                if (this.health < 0) {
                    this.health = 0;
                }
                this.damageTime = 0.65;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.healthFill, null)) {
                    this.healthFill.fillAmount = this.health / this.maximumHealth;
                }
                if (this.health === 0) {
                    this.Finish();
                }
            },
            /*RapidFire.RapidFireGame.TakeDamage end.*/

            /*RapidFire.RapidFireGame.RefreshLabels start.*/
            RefreshLabels: function () {
                if (UnityEngine.MonoBehaviour.op_Inequality(this.ammunitionLabel, null)) {
                    this.ammunitionLabel.text = this.ammoText[((Bridge.Int.mul(this.magazine, (((this.ammunition + 1) | 0))) + this.remaining) | 0)];
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.killsLabel, null)) {
                    this.killsLabel.text = this.numbers[this.kills];
                }
            },
            /*RapidFire.RapidFireGame.RefreshLabels end.*/

            /*RapidFire.RapidFireGame.EndFromCTA start.*/
            EndFromCTA: function () {
                this.Finish();
            },
            /*RapidFire.RapidFireGame.EndFromCTA end.*/

            /*RapidFire.RapidFireGame.Finish start.*/
            Finish: function () {
                var $t;
                if (this.finished) {
                    return;
                }
                this.finished = true;
                if (UnityEngine.Component.op_Inequality(this.backgroundAudio, null)) {
                    this.backgroundAudio.Stop();
                }
                if (UnityEngine.Component.op_Inequality(this.reloadAudio, null)) {
                    this.reloadAudio.Stop();
                }
                if (UnityEngine.Component.op_Inequality(this.shotAudio, null)) {
                    this.shotAudio.Stop();
                }
                this.holding = false;
                this.reloadTime = -1.0;
                if (UnityEngine.GameObject.op_Inequality(this.muzzleFlash, null)) {
                    this.muzzleFlash.SetActive(false);
                }
                if (UnityEngine.Component.op_Inequality(this.reloadMagazine, null)) {
                    this.reloadMagazine.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.reloadLabel, null)) {
                    this.reloadLabel.gameObject.SetActive(false);
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.waveLabel, null)) {
                    this.waveLabel.gameObject.SetActive(false);
                }
                if (this.zombies != null) {
                    $t = Bridge.getEnumerator(this.zombies);
                    try {
                        while ($t.moveNext()) {
                            var zombie = $t.Current;
                            if (UnityEngine.MonoBehaviour.op_Inequality(zombie, null)) {
                                zombie.Freeze();
                            }
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.resultLabel, null)) {
                    this.resultLabel.text = this.health === 0 ? "OUT OF HEALTH  /  " + this.kills + " ZOMBIES" : this.results[this.kills];
                }
                Luna.Unity.LifeCycle.GameEnded();
                if (UnityEngine.GameObject.op_Inequality(this.endCard, null)) {
                    this.endCard.SetActive(true);
                }
            },
            /*RapidFire.RapidFireGame.Finish end.*/

            /*RapidFire.RapidFireGame.Install start.*/
            Install: function () {
                if (this.finished) {
                    Luna.Unity.Playable.InstallFullGame();
                }
            },
            /*RapidFire.RapidFireGame.Install end.*/


        }
    });
    /*RapidFire.RapidFireGame end.*/

    /*RapidFire.RapidFireHoldButton start.*/
    Bridge.define("RapidFire.RapidFireHoldButton", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler,UnityEngine.EventSystems.IPointerExitHandler],
        fields: {
            game: null,
            activePointer: 0,
            pressed: false
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp",
            "OnPointerExit", "UnityEngine$EventSystems$IPointerExitHandler$OnPointerExit"
        ],
        methods: {
            /*RapidFire.RapidFireHoldButton.OnPointerDown start.*/
            OnPointerDown: function (data) {
                if (this.pressed || UnityEngine.MonoBehaviour.op_Equality(this.game, null) || data.button !== UnityEngine.EventSystems.PointerEventData.InputButton.Left) {
                    return;
                }
                if (!this.game.TryBeginFire()) {
                    return;
                }
                this.pressed = true;
                this.activePointer = data.pointerId;
            },
            /*RapidFire.RapidFireHoldButton.OnPointerDown end.*/

            /*RapidFire.RapidFireHoldButton.OnPointerUp start.*/
            OnPointerUp: function (data) {
                this.ReleasePointer(data.pointerId);
            },
            /*RapidFire.RapidFireHoldButton.OnPointerUp end.*/

            /*RapidFire.RapidFireHoldButton.OnPointerExit start.*/
            OnPointerExit: function (data) {
                this.ReleasePointer(data.pointerId);
            },
            /*RapidFire.RapidFireHoldButton.OnPointerExit end.*/

            /*RapidFire.RapidFireHoldButton.OnDisable start.*/
            OnDisable: function () {
                this.Release();
            },
            /*RapidFire.RapidFireHoldButton.OnDisable end.*/

            /*RapidFire.RapidFireHoldButton.OnApplicationFocus start.*/
            OnApplicationFocus: function (focused) {
                if (!focused) {
                    this.Release();
                }
            },
            /*RapidFire.RapidFireHoldButton.OnApplicationFocus end.*/

            /*RapidFire.RapidFireHoldButton.OnApplicationPause start.*/
            OnApplicationPause: function (paused) {
                if (paused) {
                    this.Release();
                }
            },
            /*RapidFire.RapidFireHoldButton.OnApplicationPause end.*/

            /*RapidFire.RapidFireHoldButton.ReleasePointer start.*/
            ReleasePointer: function (pointer) {
                if (this.pressed && this.activePointer === pointer) {
                    this.Release();
                }
            },
            /*RapidFire.RapidFireHoldButton.ReleasePointer end.*/

            /*RapidFire.RapidFireHoldButton.Release start.*/
            Release: function () {
                if (!this.pressed) {
                    return;
                }
                this.pressed = false;
                if (UnityEngine.MonoBehaviour.op_Inequality(this.game, null)) {
                    this.game.StopFire();
                }
            },
            /*RapidFire.RapidFireHoldButton.Release end.*/


        }
    });
    /*RapidFire.RapidFireHoldButton end.*/

    /*RapidFire.RapidFireInfinity start.*/
    Bridge.define("RapidFire.RapidFireInfinity", {
        inherits: [UnityEngine.UI.MaskableGraphic],
        methods: {
            /*RapidFire.RapidFireInfinity.Point start.*/
            Point: function (t) {
                return new pc.Vec2( Math.cos(t) * this.rectTransform.rect.width * 0.46, Math.sin(t * 2.0) * this.rectTransform.rect.height * 0.44 );
            },
            /*RapidFire.RapidFireInfinity.Point end.*/

            /*RapidFire.RapidFireInfinity.OnPopulateMesh start.*/
            OnPopulateMesh: function (vh) {
                vh.Clear();
                for (var i = 0; i < 96; i = (i + 1) | 0) {
                    var a = this.Point(i * UnityEngine.Mathf.PI * 2.0 / 96.0), b = this.Point((((i + 1) | 0)) * UnityEngine.Mathf.PI * 2.0 / 96.0);
                    var d = (b.$clone().sub( a )).clone().normalize().$clone();
                    var n = new pc.Vec2( -d.y, d.x ).scale( 3.0 );
                    var k = vh.currentVertCount;
                    vh.AddVert$1(UnityEngine.Vector3.FromVector2(a.$clone().sub( n )), UnityEngine.Color32.op_Implicit$1(this.color), pc.Vec2.ZERO.clone());
                    vh.AddVert$1(UnityEngine.Vector3.FromVector2(a.$clone().add( n )), UnityEngine.Color32.op_Implicit$1(this.color), pc.Vec2.ZERO.clone());
                    vh.AddVert$1(UnityEngine.Vector3.FromVector2(b.$clone().add( n )), UnityEngine.Color32.op_Implicit$1(this.color), pc.Vec2.ZERO.clone());
                    vh.AddVert$1(UnityEngine.Vector3.FromVector2(b.$clone().sub( n )), UnityEngine.Color32.op_Implicit$1(this.color), pc.Vec2.ZERO.clone());
                    vh.AddTriangle(k, ((k + 1) | 0), ((k + 2) | 0));
                    vh.AddTriangle(k, ((k + 2) | 0), ((k + 3) | 0));
                }
            },
            /*RapidFire.RapidFireInfinity.OnPopulateMesh end.*/


        }
    });
    /*RapidFire.RapidFireInfinity end.*/

    /*RapidFire.RapidFireLook start.*/
    Bridge.define("RapidFire.RapidFireLook", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler,UnityEngine.EventSystems.IDragHandler],
        fields: {
            viewCamera: null,
            game: null,
            sensitivity: 0,
            holdScreenToFire: false,
            screenFiring: false,
            pointer: 0,
            dragging: false,
            yaw: 0,
            pitch: 0,
            standing: null,
            lowered: false
        },
        alias: [
            "OnPointerDown", "UnityEngine$EventSystems$IPointerDownHandler$OnPointerDown",
            "OnDrag", "UnityEngine$EventSystems$IDragHandler$OnDrag",
            "OnPointerUp", "UnityEngine$EventSystems$IPointerUpHandler$OnPointerUp"
        ],
        ctors: {
            init: function () {
                this.standing = new UnityEngine.Vector3();
                this.sensitivity = 80.0;
            }
        },
        methods: {
            /*RapidFire.RapidFireLook.Awake start.*/
            Awake: function () {
                this.standing = this.viewCamera.transform.localPosition.$clone();
                var angles = this.viewCamera.transform.localEulerAngles.$clone();
                this.yaw = UnityEngine.Mathf.DeltaAngle(0.0, angles.y);
                this.pitch = UnityEngine.Mathf.DeltaAngle(0.0, angles.x);
            },
            /*RapidFire.RapidFireLook.Awake end.*/

            /*RapidFire.RapidFireLook.OnPointerDown start.*/
            OnPointerDown: function (data) {
                if (this.dragging || this.game.Finished || this.game.WaitingForCTA || data.button !== UnityEngine.EventSystems.PointerEventData.InputButton.Left) {
                    return;
                }
                this.game.StartAudio();
                this.pointer = data.pointerId;
                this.dragging = true;
                if (this.holdScreenToFire && !this.game.WaitingForTutorial) {
                    this.screenFiring = this.game.TryBeginFire();
                }
            },
            /*RapidFire.RapidFireLook.OnPointerDown end.*/

            /*RapidFire.RapidFireLook.OnDrag start.*/
            OnDrag: function (data) {
                if (!this.dragging || this.pointer !== data.pointerId || this.game.Finished || this.game.WaitingForCTA) {
                    return;
                }
                var scale = this.sensitivity / UnityEngine.Mathf.Max(1.0, UnityEngine.Screen.height);
                this.yaw = Math.max(-70.0, Math.min(this.yaw + data.delta.x * scale, 70.0));
                this.pitch = Math.max(-15.0, Math.min(this.pitch - data.delta.y * scale, 65.0));
                this.viewCamera.transform.localRotation = new pc.Quat().setFromEulerAngles_Unity( this.pitch, this.yaw, 0.0 );
            },
            /*RapidFire.RapidFireLook.OnDrag end.*/

            /*RapidFire.RapidFireLook.OnPointerUp start.*/
            OnPointerUp: function (data) {
                if (this.pointer === data.pointerId) {
                    this.ReleasePointer();
                }
            },
            /*RapidFire.RapidFireLook.OnPointerUp end.*/

            /*RapidFire.RapidFireLook.ToggleZoom start.*/
            ToggleZoom: function () {
                if (!this.game.Finished) {
                    this.viewCamera.fieldOfView = this.viewCamera.fieldOfView > 50.0 ? 40.0 : 60.0;
                }
            },
            /*RapidFire.RapidFireLook.ToggleZoom end.*/

            /*RapidFire.RapidFireLook.ToggleCrouch start.*/
            ToggleCrouch: function () {
                if (this.game.Finished) {
                    return;
                }
                this.lowered = !this.lowered;
                this.viewCamera.transform.localPosition = this.standing.$clone().add( pc.Vec3.DOWN.clone().clone().scale( (this.lowered ? 0.65 : 0.0) ) );
            },
            /*RapidFire.RapidFireLook.ToggleCrouch end.*/

            /*RapidFire.RapidFireLook.Stand start.*/
            Stand: function () {
                if (this.game.Finished) {
                    return;
                }
                this.lowered = false;
                this.viewCamera.transform.localPosition = this.standing.$clone();
            },
            /*RapidFire.RapidFireLook.Stand end.*/

            /*RapidFire.RapidFireLook.ReleasePointer start.*/
            ReleasePointer: function () {
                this.dragging = false;
                if (this.screenFiring && UnityEngine.MonoBehaviour.op_Inequality(this.game, null)) {
                    this.game.StopFire();
                }
                this.screenFiring = false;
            },
            /*RapidFire.RapidFireLook.ReleasePointer end.*/

            /*RapidFire.RapidFireLook.OnDisable start.*/
            OnDisable: function () {
                this.ReleasePointer();
            },
            /*RapidFire.RapidFireLook.OnDisable end.*/

            /*RapidFire.RapidFireLook.OnApplicationFocus start.*/
            OnApplicationFocus: function (focused) {
                if (!focused) {
                    this.ReleasePointer();
                }
            },
            /*RapidFire.RapidFireLook.OnApplicationFocus end.*/

            /*RapidFire.RapidFireLook.OnApplicationPause start.*/
            OnApplicationPause: function (paused) {
                if (paused) {
                    this.ReleasePointer();
                }
            },
            /*RapidFire.RapidFireLook.OnApplicationPause end.*/


        }
    });
    /*RapidFire.RapidFireLook end.*/

    /*RapidFire.RapidFireTextBorder start.*/
    Bridge.define("RapidFire.RapidFireTextBorder", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            source: null,
            borderRoot: null,
            layers: null
        },
        methods: {
            /*RapidFire.RapidFireTextBorder.OnEnable start.*/
            OnEnable: function () {
                this.Sync();
            },
            /*RapidFire.RapidFireTextBorder.OnEnable end.*/

            /*RapidFire.RapidFireTextBorder.LateUpdate start.*/
            LateUpdate: function () {
                this.Sync();
            },
            /*RapidFire.RapidFireTextBorder.LateUpdate end.*/

            /*RapidFire.RapidFireTextBorder.OnDisable start.*/
            OnDisable: function () {
                if (UnityEngine.Component.op_Inequality(this.borderRoot, null)) {
                    this.borderRoot.gameObject.SetActive(false);
                }
            },
            /*RapidFire.RapidFireTextBorder.OnDisable end.*/

            /*RapidFire.RapidFireTextBorder.Sync start.*/
            Sync: function () {
                if (UnityEngine.MonoBehaviour.op_Equality(this.source, null) || UnityEngine.Component.op_Equality(this.borderRoot, null) || this.layers == null) {
                    return;
                }
                var visible = this.source.enabled && this.source.gameObject.activeInHierarchy;
                if (this.borderRoot.gameObject.activeSelf !== visible) {
                    this.borderRoot.gameObject.SetActive(visible);
                }
                if (!visible) {
                    return;
                }
                var rt = this.source.rectTransform;
                this.borderRoot.anchorMin = rt.anchorMin.$clone();
                this.borderRoot.anchorMax = rt.anchorMax.$clone();
                this.borderRoot.pivot = rt.pivot.$clone();
                this.borderRoot.sizeDelta = rt.sizeDelta.$clone();
                this.borderRoot.anchoredPosition = rt.anchoredPosition.$clone();
                this.borderRoot.localRotation = rt.localRotation.$clone();
                this.borderRoot.localScale = rt.localScale.$clone();
                for (var i = 0; i < this.layers.length; i = (i + 1) | 0) {
                    var layer = this.layers[i];
                    if (UnityEngine.MonoBehaviour.op_Equality(layer, null)) {
                        continue;
                    }
                    layer.text = this.source.text;
                    layer.font = this.source.font;
                    layer.fontSize = this.source.fontSize;
                    layer.fontStyle = this.source.fontStyle;
                    layer.alignment = this.source.alignment;
                    layer.supportRichText = this.source.supportRichText;
                    layer.horizontalOverflow = this.source.horizontalOverflow;
                    layer.verticalOverflow = this.source.verticalOverflow;
                    layer.resizeTextForBestFit = this.source.resizeTextForBestFit;
                    layer.resizeTextMinSize = this.source.resizeTextMinSize;
                    layer.resizeTextMaxSize = this.source.resizeTextMaxSize;
                    layer.color = new pc.Color( 0.025, 0.035, 0.02, this.source.color.a );
                }
            },
            /*RapidFire.RapidFireTextBorder.Sync end.*/


        }
    });
    /*RapidFire.RapidFireTextBorder end.*/

    /*RapidFire.RapidFireTutorial start.*/
    Bridge.define("RapidFire.RapidFireTutorial", {
        inherits: [UnityEngine.MonoBehaviour,UnityEngine.EventSystems.IPointerDownHandler,UnityEngine.EventSystems.IPointerUpHandler,UnityEngine.EventSystems.IDragHandler],
        fields: {
            look: null,
            dimmer: null,
            path: null,
            hand: null,
            prompt: null,
            fireButton: null,
            fireHighlight: null,
            skipLookTutorial: false,
            dimFireTutorial: false,
            phase: 0,
            pointer: 0,
            forwarding: false,
            elapsed: 0
        },
        props: {
            Completed: {
                get: function () {
                    return this.phase === 2;
                }
            },
            Step: {
                get: function () {
                    return this.phase;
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
                this.dimFireTutorial = true;
            }
        },
        methods: {
            /*RapidFire.RapidFireTutorial.Awake start.*/
            Awake: function () {
                this.phase = 0;
                this.dimmer.raycastTarget = true;
                this.path.gameObject.SetActive(true);
                this.fireHighlight.gameObject.SetActive(false);
                this.prompt.text = "DRAG TO LOOK AROUND";
                if (this.skipLookTutorial) {
                    this.ShowFireTutorial();
                    this.dimmer.raycastTarget = false;
                }
            },
            /*RapidFire.RapidFireTutorial.Awake end.*/

            /*RapidFire.RapidFireTutorial.OnPointerDown start.*/
            OnPointerDown: function (data) {
                if (this.phase !== 0 || data.button !== UnityEngine.EventSystems.PointerEventData.InputButton.Left) {
                    return;
                }
                this.pointer = data.pointerId;
                this.forwarding = true;
                this.look.OnPointerDown(data);
                this.ShowFireTutorial();
            },
            /*RapidFire.RapidFireTutorial.OnPointerDown end.*/

            /*RapidFire.RapidFireTutorial.ShowFireTutorial start.*/
            ShowFireTutorial: function () {
                this.phase = 1;
                this.elapsed = 0.0;
                this.path.gameObject.SetActive(false);
                this.fireHighlight.gameObject.SetActive(true);
                if (!this.dimFireTutorial) {
                    this.dimmer.color = new pc.Color( 0, 0, 0, 0 );
                }
                this.prompt.text = this.skipLookTutorial ? "TAP FIRE TO START\nTHEN HOLD ANYWHERE" : "TAP OR HOLD TO FIRE";
            },
            /*RapidFire.RapidFireTutorial.ShowFireTutorial end.*/

            /*RapidFire.RapidFireTutorial.OnDrag start.*/
            OnDrag: function (data) {
                if (this.forwarding && this.pointer === data.pointerId) {
                    this.look.OnDrag(data);
                }
            },
            /*RapidFire.RapidFireTutorial.OnDrag end.*/

            /*RapidFire.RapidFireTutorial.OnPointerUp start.*/
            OnPointerUp: function (data) {
                if (!this.forwarding || this.pointer !== data.pointerId) {
                    return;
                }
                this.look.OnPointerUp(data);
                this.ReleasePointer();
            },
            /*RapidFire.RapidFireTutorial.OnPointerUp end.*/

            /*RapidFire.RapidFireTutorial.ReleasePointer start.*/
            ReleasePointer: function () {
                this.forwarding = false;
                if (this.phase === 1) {
                    this.dimmer.raycastTarget = false;
                }
            },
            /*RapidFire.RapidFireTutorial.ReleasePointer end.*/

            /*RapidFire.RapidFireTutorial.OnApplicationFocus start.*/
            OnApplicationFocus: function (focus) {
                if (!focus) {
                    this.ReleasePointer();
                }
            },
            /*RapidFire.RapidFireTutorial.OnApplicationFocus end.*/

            /*RapidFire.RapidFireTutorial.OnApplicationPause start.*/
            OnApplicationPause: function (pause) {
                if (pause) {
                    this.ReleasePointer();
                }
            },
            /*RapidFire.RapidFireTutorial.OnApplicationPause end.*/

            /*RapidFire.RapidFireTutorial.AcceptFire start.*/
            AcceptFire: function () {
                if (this.phase === 0) {
                    return false;
                }
                this.phase = 2;
                this.gameObject.SetActive(false);
                return true;
            },
            /*RapidFire.RapidFireTutorial.AcceptFire end.*/

            /*RapidFire.RapidFireTutorial.Update start.*/
            Update: function () {
                var $t;
                this.elapsed += UnityEngine.Time.unscaledDeltaTime;
                if (this.phase === 0) {
                    this.hand.anchorMin = ($t = new pc.Vec2( 0.5, 0.5 ), this.hand.anchorMax = $t.$clone(), $t);
                    this.hand.anchoredPosition = this.path.rectTransform.anchoredPosition.$clone().add( this.path.Point(this.elapsed * 1.6) );
                    this.hand.localScale = new pc.Vec3( 1, 1, 1 );
                } else if (this.phase === 1) {
                    this.fireHighlight.rectTransform.anchorMin = this.fireButton.anchorMin.$clone();
                    this.fireHighlight.rectTransform.anchorMax = this.fireButton.anchorMax.$clone();
                    this.fireHighlight.rectTransform.pivot = this.fireButton.pivot.$clone();
                    this.fireHighlight.rectTransform.anchoredPosition = this.fireButton.anchoredPosition.$clone();
                    this.fireHighlight.rectTransform.sizeDelta = this.fireButton.sizeDelta.$clone();
                    this.fireHighlight.rectTransform.localScale = this.fireButton.localScale.$clone();
                    this.hand.anchorMin = this.fireButton.anchorMin.$clone();
                    this.hand.anchorMax = this.fireButton.anchorMax.$clone();
                    this.hand.anchoredPosition = this.fireButton.anchoredPosition.$clone().add( this.fireButton.rect.center );
                    this.hand.localScale = new pc.Vec3( 1, 1, 1 ).clone().scale( (1.0 + 0.07 * Math.sin(this.elapsed * 6.0)) );
                }
            },
            /*RapidFire.RapidFireTutorial.Update end.*/


        }
    });
    /*RapidFire.RapidFireTutorial end.*/

    /*RapidFire.RapidFireZombie start.*/
    Bridge.define("RapidFire.RapidFireZombie", {
        inherits: [UnityEngine.MonoBehaviour],
        fields: {
            visual: null,
            leftArm: null,
            rightArm: null,
            leftLeg: null,
            rightLeg: null,
            impact: null,
            approachDistance: 0,
            speed: 0,
            respawnDelay: 0,
            attackInterval: 0,
            attackDamage: 0,
            obstacleMinimum: null,
            obstacleMaximum: null,
            attackPosition: 0,
            hitboxes: null,
            parts: null,
            positions: null,
            rotations: null,
            scales: null,
            velocities: null,
            materials: null,
            spawn: null,
            visualRest: null,
            deathTime: 0,
            walkTime: 0,
            attackTime: 0,
            attackApplied: false,
            alive: false,
            settled: false,
            frozen: false,
            canRespawn: false,
            game: null
        },
        props: {
            IsAlive: {
                get: function () {
                    return this.alive && !this.frozen;
                }
            },
            IsSettled: {
                get: function () {
                    return this.settled;
                }
            }
        },
        ctors: {
            init: function () {
                this.obstacleMinimum = new UnityEngine.Vector2();
                this.obstacleMaximum = new UnityEngine.Vector2();
                this.spawn = new UnityEngine.Vector3();
                this.visualRest = new UnityEngine.Vector3();
                this.approachDistance = 25.0;
                this.speed = 1.5;
                this.respawnDelay = 1.75;
                this.attackInterval = 2.2;
                this.attackDamage = 20;
                this.settled = true;
                this.canRespawn = true;
            }
        },
        methods: {
            /*RapidFire.RapidFireZombie.Awake start.*/
            Awake: function () {
                this.hitboxes = this.GetComponentsInChildren$1(UnityEngine.Collider, true);
                this.spawn = this.transform.localPosition.$clone();
                this.attackPosition = this.spawn.z - this.approachDistance;
                if (UnityEngine.Component.op_Equality(this.visual, null)) {
                    this.visual = this.transform;
                }
                this.visualRest = this.visual.localPosition.$clone();
                var count = this.visual.childCount;
                this.parts = System.Array.init(count, null, UnityEngine.Transform);
                this.positions = System.Array.init(count, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                this.rotations = System.Array.init(count, function (){
                    return new UnityEngine.Quaternion();
                }, UnityEngine.Quaternion);
                this.scales = System.Array.init(count, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                this.velocities = System.Array.init(count, function (){
                    return new UnityEngine.Vector3();
                }, UnityEngine.Vector3);
                this.materials = System.Array.init(count, null, System.Array.type(UnityEngine.Material));
                for (var i = 0; i < count; i = (i + 1) | 0) {
                    this.parts[i] = this.visual.GetChild(i);
                    this.positions[i] = this.parts[i].localPosition.$clone();
                    this.rotations[i] = this.parts[i].localRotation.$clone();
                    this.scales[i] = this.parts[i].localScale.$clone();
                    this.velocities[i] = new pc.Vec3( Math.sin(i * 2.3) * 1.5, 2.4 + i * 0.16, Math.cos(i * 2.3) * 1.5 );
                    var renderer = this.parts[i].GetComponent(UnityEngine.Renderer);
                    this.materials[i] = UnityEngine.Component.op_Inequality(renderer, null) ? renderer.materials : System.Array.init(0, null, UnityEngine.Material);
                }
            },
            /*RapidFire.RapidFireZombie.Awake end.*/

            /*RapidFire.RapidFireZombie.Prepare start.*/
            Prepare: function (owner) {
                var $t;
                this.game = owner;
                this.canRespawn = true;
                if (this.respawnDelay < 1.4) {
                    this.respawnDelay = 1.4;
                }
                this.alive = false;
                this.settled = true;
                this.visual.gameObject.SetActive(false);
                $t = Bridge.getEnumerator(this.hitboxes);
                try {
                    while ($t.moveNext()) {
                        var hitbox = $t.Current;
                        hitbox.enabled = false;
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                if (UnityEngine.Component.op_Inequality(this.impact, null)) {
                    this.impact.gameObject.SetActive(false);
                }
            },
            /*RapidFire.RapidFireZombie.Prepare end.*/

            /*RapidFire.RapidFireZombie.Spawn start.*/
            Spawn: function () {
                var $t, $t1;
                if (this.frozen || !this.canRespawn || (UnityEngine.MonoBehaviour.op_Inequality(this.game, null) && this.game.Finished)) {
                    return;
                }
                if (UnityEngine.MonoBehaviour.op_Inequality(this.game, null)) {
                    this.spawn = this.game.ChooseSpawn(this);
                }
                this.transform.localPosition = this.spawn.$clone();
                this.visual.localPosition = this.visualRest.$clone();
                this.visual.gameObject.SetActive(true);
                this.alive = true;
                this.settled = false;
                this.attackTime = 0.0;
                this.attackApplied = false;
                this.walkTime = this.spawn.x;
                for (var i = 0; i < this.parts.length; i = (i + 1) | 0) {
                    this.parts[i].localPosition = this.positions[i].$clone();
                    this.parts[i].localRotation = this.rotations[i].$clone();
                    this.parts[i].localScale = this.scales[i].$clone();
                    $t = Bridge.getEnumerator(this.materials[i]);
                    try {
                        while ($t.moveNext()) {
                            var material = $t.Current;
                            material.SetFloat$1("_Hit", 0.0);
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                }
                $t1 = Bridge.getEnumerator(this.hitboxes);
                try {
                    while ($t1.moveNext()) {
                        var hitbox = $t1.Current;
                        hitbox.enabled = true;
                    }
                } finally {
                    if (Bridge.is($t1, System.IDisposable)) {
                        $t1.System$IDisposable$Dispose();
                    }
                }
            },
            /*RapidFire.RapidFireZombie.Spawn end.*/

            /*RapidFire.RapidFireZombie.Hit start.*/
            Hit: function () {
                var $t, $t1;
                if (!this.IsAlive) {
                    return;
                }
                this.alive = false;
                this.deathTime = 0.0;
                $t = Bridge.getEnumerator(this.hitboxes);
                try {
                    while ($t.moveNext()) {
                        var hitbox = $t.Current;
                        hitbox.enabled = false;
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
                for (var i = 0; i < this.parts.length; i = (i + 1) | 0) {
                    $t1 = Bridge.getEnumerator(this.materials[i]);
                    try {
                        while ($t1.moveNext()) {
                            var material = $t1.Current;
                            material.SetFloat$1("_Hit", 1.0);
                        }
                    } finally {
                        if (Bridge.is($t1, System.IDisposable)) {
                            $t1.System$IDisposable$Dispose();
                        }
                    }
                }
            },
            /*RapidFire.RapidFireZombie.Hit end.*/

            /*RapidFire.RapidFireZombie.StopRespawning start.*/
            StopRespawning: function () {
                this.canRespawn = false;
            },
            /*RapidFire.RapidFireZombie.StopRespawning end.*/

            /*RapidFire.RapidFireZombie.Freeze start.*/
            Freeze: function () {
                this.frozen = true;
                this.canRespawn = false;
                if (UnityEngine.Component.op_Inequality(this.impact, null)) {
                    this.impact.gameObject.SetActive(false);
                }
            },
            /*RapidFire.RapidFireZombie.Freeze end.*/

            /*RapidFire.RapidFireZombie.Update start.*/
            Update: function () {
                if (this.frozen || this.settled || (UnityEngine.MonoBehaviour.op_Inequality(this.game, null) && (this.game.WaitingForTutorial || this.game.WaitingForCTA))) {
                    return;
                }
                var dt = UnityEngine.Mathf.Min(UnityEngine.Time.deltaTime, 0.05);
                if (!this.alive) {
                    this.BreakApart(dt);
                    return;
                }
                var position = this.transform.localPosition.$clone();
                var destination = this.attackPosition;
                if (position.z > destination) {
                    var step = dt * this.speed;
                    // Turn into the clear lane before crossing the parked vehicle's rear edge.
                    var behindCar = position.z > this.obstacleMinimum.y && position.z - step < this.obstacleMaximum.y + 1.0;
                    var inCarLane = position.x > this.obstacleMinimum.x && position.x < this.obstacleMaximum.x;
                    if (behindCar && inCarLane) {
                        position.x = UnityEngine.Mathf.MoveTowards(position.x, this.obstacleMaximum.x + 0.05, step);
                    } else {
                        position.z = UnityEngine.Mathf.MoveTowards(position.z, destination, step);
                    }
                    this.transform.localPosition = position.$clone();
                    this.walkTime += dt;
                    this.PoseWalk(Math.sin(this.walkTime * 7.5));
                    return;
                }
                this.attackTime += dt;
                var lunge = Math.sin(Math.max(0, Math.min(1, this.attackTime / 0.8)) * UnityEngine.Mathf.PI);
                this.visual.localPosition = this.visualRest.$clone();
                if (UnityEngine.Component.op_Inequality(this.leftArm, null)) {
                    this.leftArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( -100.0 + lunge * 70.0, 0.0, 0.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.rightArm, null)) {
                    this.rightArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( -100.0 + lunge * 70.0, 0.0, 0.0 );
                }
                if (this.attackTime >= 0.4 && !this.attackApplied) {
                    this.attackApplied = true;
                    if (UnityEngine.MonoBehaviour.op_Inequality(this.game, null)) {
                        this.game.TakeDamage(this.attackDamage);
                    }
                }
                if (this.attackTime >= this.attackInterval) {
                    this.attackTime = 0.0;
                    this.attackApplied = false;
                }
            },
            /*RapidFire.RapidFireZombie.Update end.*/

            /*RapidFire.RapidFireZombie.PoseWalk start.*/
            PoseWalk: function (stride) {
                if (UnityEngine.Component.op_Inequality(this.leftArm, null)) {
                    this.leftArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( -66.0 - stride * 9.0, 0.0, 3.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.rightArm, null)) {
                    this.rightArm.localRotation = new pc.Quat().setFromEulerAngles_Unity( -66.0 + stride * 9.0, 0.0, -3.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.leftLeg, null)) {
                    this.leftLeg.localRotation = new pc.Quat().setFromEulerAngles_Unity( stride * 19.0, 0.0, 0.0 );
                }
                if (UnityEngine.Component.op_Inequality(this.rightLeg, null)) {
                    this.rightLeg.localRotation = new pc.Quat().setFromEulerAngles_Unity( -stride * 19.0, 0.0, 0.0 );
                }
            },
            /*RapidFire.RapidFireZombie.PoseWalk end.*/

            /*RapidFire.RapidFireZombie.BreakApart start.*/
            BreakApart: function (dt) {
                var $t;
                this.deathTime += dt;
                if (this.deathTime < 0.12) {
                    return;
                }
                var time = this.deathTime - 0.12;
                for (var i = 0; i < this.parts.length; i = (i + 1) | 0) {
                    var position = this.positions[i].$clone().add( this.velocities[i].$clone().clone().scale( time ) ).add( pc.Vec3.DOWN.clone().clone().scale( (5.0 * time * time) ) );
                    if (position.y < 0.2) {
                        position.y = 0.2;
                    }
                    this.parts[i].localPosition = position.$clone();
                    this.parts[i].localRotation = this.rotations[i].clone().mul( new pc.Quat().setFromEulerAngles_Unity( time * (140.0 + i * 33.0), time * 90.0, time * 130.0 ) );
                    this.parts[i].localScale = this.scales[i].$clone().clone().scale( (1.0 - Math.max(0, Math.min(1, (time - 0.8) / 0.45))) );
                    $t = Bridge.getEnumerator(this.materials[i]);
                    try {
                        while ($t.moveNext()) {
                            var material = $t.Current;
                            material.SetFloat$1("_Hit", Math.max(0, Math.min(1, 1.0 - time * 3.0)));
                        }
                    } finally {
                        if (Bridge.is($t, System.IDisposable)) {
                            $t.System$IDisposable$Dispose();
                        }
                    }
                }
                if (this.deathTime >= 1.37) {
                    this.visual.gameObject.SetActive(false);
                }
                if (this.deathTime < this.respawnDelay) {
                    return;
                }
                this.settled = true;
                if (this.canRespawn && UnityEngine.MonoBehaviour.op_Inequality(this.game, null) && !this.game.Finished) {
                    this.Spawn();
                }
            },
            /*RapidFire.RapidFireZombie.BreakApart end.*/

            /*RapidFire.RapidFireZombie.OnDestroy start.*/
            OnDestroy: function () {
                var $t, $t1;
                if (this.materials == null) {
                    return;
                }
                $t = Bridge.getEnumerator(this.materials);
                try {
                    while ($t.moveNext()) {
                        var group = $t.Current;
                        $t1 = Bridge.getEnumerator(group);
                        try {
                            while ($t1.moveNext()) {
                                var material = $t1.Current;
                                UnityEngine.Object.Destroy(material);
                            }
                        } finally {
                            if (Bridge.is($t1, System.IDisposable)) {
                                $t1.System$IDisposable$Dispose();
                            }
                        }
                    }
                } finally {
                    if (Bridge.is($t, System.IDisposable)) {
                        $t.System$IDisposable$Dispose();
                    }
                }
            },
            /*RapidFire.RapidFireZombie.OnDestroy end.*/


        }
    });
    /*RapidFire.RapidFireZombie end.*/

    if ( MODULE_reflection ) {
    var $m = Bridge.setMetadata,
        $n = ["System","UnityEngine","RapidFire","UnityEngine.UI","UnityEngine.EventSystems"];

    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty start.*/
    $m("IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty", function () { return {"att":1048577,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"}]}; }, $n);
    /*IAmAnEmptyScriptJustToMakeCodelessProjectsCompileProperty end.*/

    /*RapidFire.LunaController start.*/
    $m("RapidFire.LunaController", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"BeginGameplay","t":8,"sn":"BeginGameplay","rt":$n[0].Void},{"a":2,"n":"ClickTimedCTA","t":8,"sn":"ClickTimedCTA","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"CTAReady","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_CTAReady","t":8,"rt":$n[0].Boolean,"fg":"CTAReady","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"s":{"a":1,"n":"set_CTAReady","t":8,"p":[$n[0].Boolean],"rt":$n[0].Void,"fs":"CTAReady"},"fn":"CTAReady"},{"at":[new UnityEngine.LunaPlaygroundAssetAttribute("BGM", 0, null)],"a":2,"n":"BGM","t":4,"rt":$n[1].AudioClip,"sn":"BGM"},{"a":1,"n":"clicked","t":4,"rt":$n[0].Boolean,"sn":"clicked","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"game","t":4,"rt":$n[2].RapidFireGame,"sn":"game"},{"a":1,"n":"started","t":4,"rt":$n[0].Boolean,"sn":"started","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.LunaPlaygroundFieldAttribute("time", -1, null, false, null),new UnityEngine.TooltipAttribute("Seconds from the first shot until the transparent CTA is enabled. 0 disables the timer.")],"a":2,"n":"time","t":4,"rt":$n[0].Single,"sn":"time","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"transparentCTA","t":4,"rt":$n[1].GameObject,"sn":"transparentCTA"},{"a":1,"backing":true,"n":"<CTAReady>k__BackingField","t":4,"rt":$n[0].Boolean,"sn":"CTAReady","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*RapidFire.LunaController end.*/

    /*RapidFire.RapidFireCanvasFit start.*/
    $m("RapidFire.RapidFireCanvasFit", function () { return {"att":1048833,"a":2,"at":[new UnityEngine.ExecuteAlwaysAttribute(),new UnityEngine.RequireComponent.ctor(UnityEngine.Canvas)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"FitCapture","t":8,"pi":[{"n":"width","pt":$n[0].Int32,"ps":0},{"n":"height","pt":$n[0].Int32,"ps":1}],"sn":"FitCapture","rt":$n[0].Void,"p":[$n[0].Int32,$n[0].Int32]},{"a":1,"n":"FitWeapon","t":8,"pi":[{"n":"aspect","pt":$n[0].Single,"ps":0}],"sn":"FitWeapon","rt":$n[0].Void,"p":[$n[0].Single]},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"canvas","t":4,"rt":$n[1].Canvas,"sn":"canvas"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"renderCamera","t":4,"rt":$n[1].Camera,"sn":"renderCamera"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"weaponMount","t":4,"rt":$n[1].Transform,"sn":"weaponMount"}]}; }, $n);
    /*RapidFire.RapidFireCanvasFit end.*/

    /*RapidFire.RapidFireEndCardMotion start.*/
    $m("RapidFire.RapidFireEndCardMotion", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"buttonRestScale","t":4,"rt":$n[1].Vector3,"sn":"buttonRestScale"},{"a":1,"n":"cachedScale","t":4,"rt":$n[0].Boolean,"sn":"cachedScale","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"panel","t":4,"rt":$n[1].CanvasGroup,"sn":"panel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"playButton","t":4,"rt":$n[1].CanvasGroup,"sn":"playButton"}]}; }, $n);
    /*RapidFire.RapidFireEndCardMotion end.*/

    /*RapidFire.RapidFireGame start.*/
    $m("RapidFire.RapidFireGame", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":2,"n":"BeginFire","t":8,"sn":"BeginFire","rt":$n[0].Void},{"a":2,"n":"ChooseSpawn","t":8,"pi":[{"n":"owner","pt":$n[2].RapidFireZombie,"ps":0}],"sn":"ChooseSpawn","rt":$n[1].Vector3,"p":[$n[2].RapidFireZombie]},{"a":2,"n":"EndFromCTA","t":8,"sn":"EndFromCTA","rt":$n[0].Void},{"a":1,"n":"Finish","t":8,"sn":"Finish","rt":$n[0].Void},{"a":2,"n":"Install","t":8,"sn":"Install","rt":$n[0].Void},{"a":1,"n":"OnApplicationFocus","t":8,"pi":[{"n":"focused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationFocus","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnApplicationPause","t":8,"pi":[{"n":"paused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationPause","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":1,"n":"RefreshLabels","t":8,"sn":"RefreshLabels","rt":$n[0].Void},{"a":2,"n":"Reload","t":8,"sn":"Reload","rt":$n[0].Void},{"a":1,"n":"Shoot","t":8,"sn":"Shoot","rt":$n[0].Void},{"a":1,"n":"Start","t":8,"sn":"Start","rt":$n[0].Void},{"a":2,"n":"StartAudio","t":8,"sn":"StartAudio","rt":$n[0].Void},{"a":2,"n":"StopFire","t":8,"sn":"StopFire","rt":$n[0].Void},{"a":2,"n":"TakeDamage","t":8,"pi":[{"n":"damage","pt":$n[0].Int32,"ps":0}],"sn":"TakeDamage","rt":$n[0].Void,"p":[$n[0].Int32]},{"a":2,"n":"TryBeginFire","t":8,"sn":"TryBeginFire","rt":$n[0].Boolean,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":1,"n":"UpdateWeapon","t":8,"pi":[{"n":"dt","pt":$n[0].Single,"ps":0}],"sn":"UpdateWeapon","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"Finished","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_Finished","t":8,"rt":$n[0].Boolean,"fg":"Finished","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"Finished"},{"a":2,"n":"Health","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Health","t":8,"rt":$n[0].Int32,"fg":"Health","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Health"},{"a":2,"n":"Kills","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Kills","t":8,"rt":$n[0].Int32,"fg":"Kills","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Kills"},{"a":2,"n":"Magazine","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Magazine","t":8,"rt":$n[0].Int32,"fg":"Magazine","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Magazine"},{"a":2,"n":"Reloading","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_Reloading","t":8,"rt":$n[0].Boolean,"fg":"Reloading","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"Reloading"},{"a":2,"n":"Remaining","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Remaining","t":8,"rt":$n[0].Int32,"fg":"Remaining","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Remaining"},{"a":2,"n":"WaitingForCTA","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_WaitingForCTA","t":8,"rt":$n[0].Boolean,"fg":"WaitingForCTA","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"WaitingForCTA"},{"a":2,"n":"WaitingForTutorial","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_WaitingForTutorial","t":8,"rt":$n[0].Boolean,"fg":"WaitingForTutorial","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"WaitingForTutorial"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"aimCamera","t":4,"rt":$n[1].Camera,"sn":"aimCamera"},{"a":1,"n":"ammoText","t":4,"rt":$n[0].Array.type(System.String),"sn":"ammoText"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ammunition","t":4,"rt":$n[0].Int32,"sn":"ammunition","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"ammunitionLabel","t":4,"rt":$n[3].Text,"sn":"ammunitionLabel"},{"a":1,"n":"audioStarted","t":4,"rt":$n[0].Boolean,"sn":"audioStarted","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"backgroundAudio","t":4,"rt":$n[1].AudioSource,"sn":"backgroundAudio"},{"a":1,"n":"cooldown","t":4,"rt":$n[0].Single,"sn":"cooldown","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"damageOverlay","t":4,"rt":$n[3].Image,"sn":"damageOverlay"},{"a":1,"n":"damageTime","t":4,"rt":$n[0].Single,"sn":"damageTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"endCard","t":4,"rt":$n[1].GameObject,"sn":"endCard"},{"a":1,"n":"finished","t":4,"rt":$n[0].Boolean,"sn":"finished","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"flashTime","t":4,"rt":$n[0].Single,"sn":"flashTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"guidedTutorial","t":4,"rt":$n[2].RapidFireTutorial,"sn":"guidedTutorial"},{"a":1,"n":"handRest","t":4,"rt":$n[1].Vector3,"sn":"handRest"},{"a":1,"n":"handRotation","t":4,"rt":$n[1].Quaternion,"sn":"handRotation"},{"a":1,"n":"health","t":4,"rt":$n[0].Int32,"sn":"health","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"healthFill","t":4,"rt":$n[3].Image,"sn":"healthFill"},{"a":1,"n":"holding","t":4,"rt":$n[0].Boolean,"sn":"holding","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"kills","t":4,"rt":$n[0].Int32,"sn":"kills","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"killsLabel","t":4,"rt":$n[3].Text,"sn":"killsLabel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"lunaController","t":4,"rt":$n[2].LunaController,"sn":"lunaController"},{"a":1,"n":"magazine","t":4,"rt":$n[0].Int32,"sn":"magazine","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"magazineCapacity","t":4,"rt":$n[0].Int32,"sn":"magazineCapacity","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"magazineRest","t":4,"rt":$n[1].Vector3,"sn":"magazineRest"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"maximumHealth","t":4,"rt":$n[0].Int32,"sn":"maximumHealth","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"muzzleFlash","t":4,"rt":$n[1].GameObject,"sn":"muzzleFlash"},{"a":1,"n":"numbers","t":4,"rt":$n[0].Array.type(System.String),"sn":"numbers"},{"a":1,"n":"recoil","t":4,"rt":$n[0].Single,"sn":"recoil","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"reloadAudio","t":4,"rt":$n[1].AudioSource,"sn":"reloadAudio"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"reloadDuration","t":4,"rt":$n[0].Single,"sn":"reloadDuration","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"reloadHand","t":4,"rt":$n[1].Transform,"sn":"reloadHand"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"reloadLabel","t":4,"rt":$n[3].Text,"sn":"reloadLabel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"reloadMagazine","t":4,"rt":$n[1].Transform,"sn":"reloadMagazine"},{"a":1,"n":"reloadTime","t":4,"rt":$n[0].Single,"sn":"reloadTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"remaining","t":4,"rt":$n[0].Int32,"sn":"remaining","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"resultLabel","t":4,"rt":$n[3].Text,"sn":"resultLabel"},{"a":1,"n":"results","t":4,"rt":$n[0].Array.type(System.String),"sn":"results"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"shotAudio","t":4,"rt":$n[1].AudioSource,"sn":"shotAudio"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"shotsPerSecond","t":4,"rt":$n[0].Single,"sn":"shotsPerSecond","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"tutorial","t":4,"rt":$n[1].GameObject,"sn":"tutorial"},{"at":[new UnityEngine.SerializeFieldAttribute(),new UnityEngine.HideInInspector()],"a":1,"n":"waveDelay","t":4,"rt":$n[0].Single,"sn":"waveDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute(),new UnityEngine.HideInInspector()],"a":1,"n":"waveLabel","t":4,"rt":$n[3].Text,"sn":"waveLabel"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"weapon","t":4,"rt":$n[1].Transform,"sn":"weapon"},{"a":1,"n":"weaponRest","t":4,"rt":$n[1].Vector3,"sn":"weaponRest"},{"a":1,"n":"weaponRotation","t":4,"rt":$n[1].Quaternion,"sn":"weaponRotation"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"zombies","t":4,"rt":System.Array.type(RapidFire.RapidFireZombie),"sn":"zombies"}]}; }, $n);
    /*RapidFire.RapidFireGame end.*/

    /*RapidFire.RapidFireHoldButton start.*/
    $m("RapidFire.RapidFireHoldButton", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"OnApplicationFocus","t":8,"pi":[{"n":"focused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationFocus","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnApplicationPause","t":8,"pi":[{"n":"paused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationPause","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerExit","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerExit","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":1,"n":"Release","t":8,"sn":"Release","rt":$n[0].Void},{"a":1,"n":"ReleasePointer","t":8,"pi":[{"n":"pointer","pt":$n[0].Int32,"ps":0}],"sn":"ReleasePointer","rt":$n[0].Void,"p":[$n[0].Int32]},{"a":1,"n":"activePointer","t":4,"rt":$n[0].Int32,"sn":"activePointer","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"game","t":4,"rt":$n[2].RapidFireGame,"sn":"game"},{"a":1,"n":"pressed","t":4,"rt":$n[0].Boolean,"sn":"pressed","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*RapidFire.RapidFireHoldButton end.*/

    /*RapidFire.RapidFireInfinity start.*/
    $m("RapidFire.RapidFireInfinity", function () { return {"att":1048833,"a":2,"at":[new UnityEngine.RequireComponent.ctor(UnityEngine.CanvasRenderer)],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"ov":true,"a":3,"n":"OnPopulateMesh","t":8,"pi":[{"n":"vh","pt":$n[3].VertexHelper,"ps":0}],"sn":"OnPopulateMesh","rt":$n[0].Void,"p":[$n[3].VertexHelper]},{"a":2,"n":"Point","t":8,"pi":[{"n":"t","pt":$n[0].Single,"ps":0}],"sn":"Point","rt":$n[1].Vector2,"p":[$n[0].Single]}]}; }, $n);
    /*RapidFire.RapidFireInfinity end.*/

    /*RapidFire.RapidFireLook start.*/
    $m("RapidFire.RapidFireLook", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"OnApplicationFocus","t":8,"pi":[{"n":"focused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationFocus","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnApplicationPause","t":8,"pi":[{"n":"paused","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationPause","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":1,"n":"ReleasePointer","t":8,"sn":"ReleasePointer","rt":$n[0].Void},{"a":2,"n":"Stand","t":8,"sn":"Stand","rt":$n[0].Void},{"a":2,"n":"ToggleCrouch","t":8,"sn":"ToggleCrouch","rt":$n[0].Void},{"a":2,"n":"ToggleZoom","t":8,"sn":"ToggleZoom","rt":$n[0].Void},{"a":1,"n":"dragging","t":4,"rt":$n[0].Boolean,"sn":"dragging","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"game","t":4,"rt":$n[2].RapidFireGame,"sn":"game"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"holdScreenToFire","t":4,"rt":$n[0].Boolean,"sn":"holdScreenToFire","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"lowered","t":4,"rt":$n[0].Boolean,"sn":"lowered","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"pitch","t":4,"rt":$n[0].Single,"sn":"pitch","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"pointer","t":4,"rt":$n[0].Int32,"sn":"pointer","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"screenFiring","t":4,"rt":$n[0].Boolean,"sn":"screenFiring","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"sensitivity","t":4,"rt":$n[0].Single,"sn":"sensitivity","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"standing","t":4,"rt":$n[1].Vector3,"sn":"standing"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"viewCamera","t":4,"rt":$n[1].Camera,"sn":"viewCamera"},{"a":1,"n":"yaw","t":4,"rt":$n[0].Single,"sn":"yaw","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*RapidFire.RapidFireLook end.*/

    /*RapidFire.RapidFireTextBorder start.*/
    $m("RapidFire.RapidFireTextBorder", function () { return {"att":1048833,"a":2,"at":[new UnityEngine.ExecuteAlwaysAttribute()],"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"LateUpdate","t":8,"sn":"LateUpdate","rt":$n[0].Void},{"a":1,"n":"OnDisable","t":8,"sn":"OnDisable","rt":$n[0].Void},{"a":1,"n":"OnEnable","t":8,"sn":"OnEnable","rt":$n[0].Void},{"a":1,"n":"Sync","t":8,"sn":"Sync","rt":$n[0].Void},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"borderRoot","t":4,"rt":$n[1].RectTransform,"sn":"borderRoot"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"layers","t":4,"rt":System.Array.type(UnityEngine.UI.Text),"sn":"layers"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"source","t":4,"rt":$n[3].Text,"sn":"source"}]}; }, $n);
    /*RapidFire.RapidFireTextBorder end.*/

    /*RapidFire.RapidFireTutorial start.*/
    $m("RapidFire.RapidFireTutorial", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":2,"n":"AcceptFire","t":8,"sn":"AcceptFire","rt":$n[0].Boolean,"box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"OnApplicationFocus","t":8,"pi":[{"n":"focus","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationFocus","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":1,"n":"OnApplicationPause","t":8,"pi":[{"n":"pause","pt":$n[0].Boolean,"ps":0}],"sn":"OnApplicationPause","rt":$n[0].Void,"p":[$n[0].Boolean]},{"a":2,"n":"OnDrag","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnDrag","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerDown","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerDown","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":2,"n":"OnPointerUp","t":8,"pi":[{"n":"data","pt":$n[4].PointerEventData,"ps":0}],"sn":"OnPointerUp","rt":$n[0].Void,"p":[$n[4].PointerEventData]},{"a":1,"n":"ReleasePointer","t":8,"sn":"ReleasePointer","rt":$n[0].Void},{"a":1,"n":"ShowFireTutorial","t":8,"sn":"ShowFireTutorial","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"Completed","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_Completed","t":8,"rt":$n[0].Boolean,"fg":"Completed","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"Completed"},{"a":2,"n":"Step","t":16,"rt":$n[0].Int32,"g":{"a":2,"n":"get_Step","t":8,"rt":$n[0].Int32,"fg":"Step","box":function ($v) { return Bridge.box($v, System.Int32);}},"fn":"Step"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"dimFireTutorial","t":4,"rt":$n[0].Boolean,"sn":"dimFireTutorial","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"dimmer","t":4,"rt":$n[3].Image,"sn":"dimmer"},{"a":1,"n":"elapsed","t":4,"rt":$n[0].Single,"sn":"elapsed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fireButton","t":4,"rt":$n[1].RectTransform,"sn":"fireButton"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"fireHighlight","t":4,"rt":$n[3].Image,"sn":"fireHighlight"},{"a":1,"n":"forwarding","t":4,"rt":$n[0].Boolean,"sn":"forwarding","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"hand","t":4,"rt":$n[1].RectTransform,"sn":"hand"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"look","t":4,"rt":$n[2].RapidFireLook,"sn":"look"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"path","t":4,"rt":$n[2].RapidFireInfinity,"sn":"path"},{"a":1,"n":"phase","t":4,"rt":$n[0].Int32,"sn":"phase","box":function ($v) { return Bridge.box($v, System.Int32);}},{"a":1,"n":"pointer","t":4,"rt":$n[0].Int32,"sn":"pointer","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"prompt","t":4,"rt":$n[3].Text,"sn":"prompt"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"skipLookTutorial","t":4,"rt":$n[0].Boolean,"sn":"skipLookTutorial","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}}]}; }, $n);
    /*RapidFire.RapidFireTutorial end.*/

    /*RapidFire.RapidFireZombie start.*/
    $m("RapidFire.RapidFireZombie", function () { return {"att":1048833,"a":2,"m":[{"a":2,"isSynthetic":true,"n":".ctor","t":1,"sn":"ctor"},{"a":1,"n":"Awake","t":8,"sn":"Awake","rt":$n[0].Void},{"a":1,"n":"BreakApart","t":8,"pi":[{"n":"dt","pt":$n[0].Single,"ps":0}],"sn":"BreakApart","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"Freeze","t":8,"sn":"Freeze","rt":$n[0].Void},{"a":2,"n":"Hit","t":8,"sn":"Hit","rt":$n[0].Void},{"a":1,"n":"OnDestroy","t":8,"sn":"OnDestroy","rt":$n[0].Void},{"a":1,"n":"PoseWalk","t":8,"pi":[{"n":"stride","pt":$n[0].Single,"ps":0}],"sn":"PoseWalk","rt":$n[0].Void,"p":[$n[0].Single]},{"a":2,"n":"Prepare","t":8,"pi":[{"n":"owner","pt":$n[2].RapidFireGame,"ps":0}],"sn":"Prepare","rt":$n[0].Void,"p":[$n[2].RapidFireGame]},{"a":2,"n":"Spawn","t":8,"sn":"Spawn","rt":$n[0].Void},{"a":2,"n":"StopRespawning","t":8,"sn":"StopRespawning","rt":$n[0].Void},{"a":1,"n":"Update","t":8,"sn":"Update","rt":$n[0].Void},{"a":2,"n":"IsAlive","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsAlive","t":8,"rt":$n[0].Boolean,"fg":"IsAlive","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsAlive"},{"a":2,"n":"IsSettled","t":16,"rt":$n[0].Boolean,"g":{"a":2,"n":"get_IsSettled","t":8,"rt":$n[0].Boolean,"fg":"IsSettled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},"fn":"IsSettled"},{"a":1,"n":"alive","t":4,"rt":$n[0].Boolean,"sn":"alive","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"approachDistance","t":4,"rt":$n[0].Single,"sn":"approachDistance","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"attackApplied","t":4,"rt":$n[0].Boolean,"sn":"attackApplied","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"attackDamage","t":4,"rt":$n[0].Int32,"sn":"attackDamage","box":function ($v) { return Bridge.box($v, System.Int32);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"attackInterval","t":4,"rt":$n[0].Single,"sn":"attackInterval","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"attackPosition","t":4,"rt":$n[0].Single,"sn":"attackPosition","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"attackTime","t":4,"rt":$n[0].Single,"sn":"attackTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"canRespawn","t":4,"rt":$n[0].Boolean,"sn":"canRespawn","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"deathTime","t":4,"rt":$n[0].Single,"sn":"deathTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"frozen","t":4,"rt":$n[0].Boolean,"sn":"frozen","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"game","t":4,"rt":$n[2].RapidFireGame,"sn":"game"},{"a":1,"n":"hitboxes","t":4,"rt":System.Array.type(UnityEngine.Collider),"sn":"hitboxes"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"impact","t":4,"rt":$n[1].Transform,"sn":"impact"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"leftArm","t":4,"rt":$n[1].Transform,"sn":"leftArm"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"leftLeg","t":4,"rt":$n[1].Transform,"sn":"leftLeg"},{"a":1,"n":"materials","t":4,"rt":System.Array.type(System.Array.type(UnityEngine.Material)),"sn":"materials"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"obstacleMaximum","t":4,"rt":$n[1].Vector2,"sn":"obstacleMaximum"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"obstacleMinimum","t":4,"rt":$n[1].Vector2,"sn":"obstacleMinimum"},{"a":1,"n":"parts","t":4,"rt":System.Array.type(UnityEngine.Transform),"sn":"parts"},{"a":1,"n":"positions","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"positions"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"respawnDelay","t":4,"rt":$n[0].Single,"sn":"respawnDelay","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"rightArm","t":4,"rt":$n[1].Transform,"sn":"rightArm"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"rightLeg","t":4,"rt":$n[1].Transform,"sn":"rightLeg"},{"a":1,"n":"rotations","t":4,"rt":System.Array.type(UnityEngine.Quaternion),"sn":"rotations"},{"a":1,"n":"scales","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"scales"},{"a":1,"n":"settled","t":4,"rt":$n[0].Boolean,"sn":"settled","box":function ($v) { return Bridge.box($v, System.Boolean, System.Boolean.toString);}},{"a":1,"n":"spawn","t":4,"rt":$n[1].Vector3,"sn":"spawn"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"speed","t":4,"rt":$n[0].Single,"sn":"speed","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}},{"a":1,"n":"velocities","t":4,"rt":System.Array.type(UnityEngine.Vector3),"sn":"velocities"},{"at":[new UnityEngine.SerializeFieldAttribute()],"a":1,"n":"visual","t":4,"rt":$n[1].Transform,"sn":"visual"},{"a":1,"n":"visualRest","t":4,"rt":$n[1].Vector3,"sn":"visualRest"},{"a":1,"n":"walkTime","t":4,"rt":$n[0].Single,"sn":"walkTime","box":function ($v) { return Bridge.box($v, System.Single, System.Single.format, System.Single.getHashCode);}}]}; }, $n);
    /*RapidFire.RapidFireZombie end.*/

    }});
