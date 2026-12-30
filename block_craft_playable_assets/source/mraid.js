
	var dapiEvents = {};
	var dapiImpl = {
		isReady: function() {
			return !1;
		},
		addEventListener: function(event, f) {
			if (!(event in dapiEvents)) {
				dapiEvents[event] = [];
			}
	        dapiEvents[event].push(f);
		},
		removeEventListener: function(event, f) {
			if (!(event in dapiEvents)) {
				return;
			}
			if(dapiEvents[event].indexOf(f) != -1) {
        		dapiEvents[event].splice(dapiEvents[event].indexOf(f), 1);
    		}   
		},
		isDemoDapi: !0,
		isViewable: function() { 
			return true;
		},
		getScreenSize: function() {
			return {
				width: window.innerWidth,
				height: window.innerHeight,
			};
		},	 		
		getAudioVolume: function() {
			return 0;
		},
        /* hack for some strange creatives */
		getAudiovolume: function() {
			return 0;
		},
		getAdData: function() {
			return {};
		},		
	    getDeviceData: function() {
			return {};
		},
		openStoreUrl: function(callback, params) {
			console.log('open store url', callback, params);
		},
		setOrientationProperties: function(props) {
			console.log('setOrientationProperties', props)
		},
	};
	/*
	   [AD-862] https://youtrack.appmagic.rocks/agiles/196-7/current?issue=AD-862
	   dapi отдаём только тем креативам, которые не объявили другой api.
	   Часть playable использует наличие dapi как информацию о том, чтобы получить размера креатива от хоста. И после этого
	   пропускает собственный расчёт вёрстки. Что приводит к бексконечной загрузке
	*/
	Object.defineProperty(window, 'dapi', {
		configurable: true,
		get: function() {
			var api = (window.playableEnv && window.playableEnv.apiName) || window.apiName;
			if (api && String(api).toLowerCase() !== 'dapi') {
				return undefined;
			}
			return dapiImpl;
		},
		set: function(value) {
			dapiImpl = value;
		},
	});
	var mraidEvents = {};
	var mraidState = "loading";
	window.mraid = {
		getState: function() {
			return mraidState;
		},
		getScreenSize: function() {
			return {
				width: window.innerWidth,
				height: window.innerHeight,
			};
		},
	    addEventListener: function(event, f) {
	        if (!(event in mraidEvents)) {
				mraidEvents[event] = [];
			}
	        mraidEvents[event].push(f);
		},
	    removeEventListener: function(event, f) {
	        if (!(event in mraidEvents)) {
				return;
			}
			if(mraidEvents[event].indexOf(f) != -1) {
        		mraidEvents[event].splice(mraidEvents[event].indexOf(f), 1);
    		}   
		},	  
	    isViewable: function() {
			return true;
		},
	    getMaxSize: function() {
			return {
				width: window.innerWidth,
				height: window.innerHeight,
			};
		},
	    open: function(url) {
			// a playable may call it on its own, and the popup freezes a headless screenshot
			if (!navigator.userActivation || navigator.userActivation.isActive) {
				window.open(url);
			}
		},
	    setOrientationProperties: function(props) {
			console.log('setOrientationProperties', props);
		},
		getVersion: function() {
			return "2.0";
		},
		useCustomClose: function(boolValue) {
			console.log('useCustomClose', boolValue)
		},
	};
	window.addEventListener('load', function() {
		setTimeout(function() {
			mraidState = "default";
			if ('ready' in mraidEvents) {
				mraidEvents['ready'].forEach(function(event) {
					event();
				});
			}		
			if ('ready' in dapiEvents) {
				dapiEvents['ready'].forEach(function(event) {
					event();
				});
			}
			/*
			   [AD-862] https://youtrack.appmagic.rocks/agiles/196-7/current?issue=AD-862
			   moloco и unity отдают шаблон-плеер, который держит настоящий креатив во
			   вложенном iframe и шлёт ему "mraidbridge:ready" только после того, как нативный sdk
			   позовёт эти функции. В браузере sdk нет, в итоге креатив остается в состоянии loading, и
			   не начинает грузиться. Обе функции - api самого шаблона, то есть
			   мы делаем то, что делает sdk.
			*/
			if (typeof window.notifyReadyEvent === 'function') {
				window.notifyReadyEvent();
			}
			if (typeof window.setIsViewable === 'function') {
				window.setIsViewable(true);
			}
		}, 1000);
	});
