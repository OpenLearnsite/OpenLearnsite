isconneted=false;// 连接状态
		
function voiceplay(){
	var audio = document.getElementById("audio");
	audio.src = '../code/code.ogg';
	audio.play();
}


function message() {
    var a = $.blinkTitle.show();
    setTimeout(function () {
        $.blinkTitle.clear(a)
    }, 8e3)
}

function Progress(n) {
	var msgstr="上传进度"+n+"%";
	$('#progress').LineProgressbar({
		percentage: 100,radius: '10px'
	});
	//console.log(msgstr);
}

// 上传图片
let upone = new fcup({
  id: "upphoto", // 绑定id
  url: "upchat.ashx", // url地址	  
  type: "jpg,png,jpeg,gif,txt,pdf,mp3,ogg,mp4,wav,docx,xlsx,pptx,py,sb3,psd,rar,zip,md", // 限制上传类型，为空不限制  
  // 上传成功回调，回调会根据切片循环，要终止上传循环，必须要return false，成功的情况下要始终返回true;
  //max_size: "1000", // 上传文件最大M数，单位为M，默认200M
  error_msg: {
     1000: "未找到上传id",
     1001: "允许发送的图片格式和附件格式为jpg,png,jpeg,gif,txt,pdf,mp3,mp4,wav,docx,xlsx,pptx,py,sb3,psd,rar,zip",
	 1002: "上传文件过小",
	 1003: "上传文件过大",
	 1004: "上传请求超时"
  },

  // 上传进度事件
  progress: (num, other) => {
	 Progress(num);
  },
	  
  success: (res) => {
	 let data = res ? eval('(' + res + ')') : '';
	 let url = data.url ;
	 if (data.status == 2) {
			//console.log(url); // 
			var fileName = url.match(/[^\/]*$/)[0];
			var fileExt = fileName.substring(fileName.lastIndexOf('.') + 1);	
			var urlext="../images/FileType/" + fileExt + ".gif";//文件类型图标
            var urlico="<img src='"+urlext+"' />";
			var uploadhtml="";
			switch(fileExt){
				case "jpg":	
				case "jpeg":	
				case "png":	
				case "gif":					
					uploadhtml="<img class='chatpic' src='"+url+"' title='"+fileName+"' />";
					break;
				case "mp3":
					uploadhtml="<audio src='"+url+"' title='"+fileName+"' controls>"+fileName+"</audio>";
					break;
				case "mp4":	
				case "ogg":			
					uploadhtml="<video src='"+url+"'  width='320' height='240' title='"+fileName+"' controls>"+fileName+"</video>";
					break;
				default:
					uploadhtml="<a href='"+url+"' target='_blank' title='点击下载' >"+urlico+fileName+"</a>";
					break;
			}			
			//$(".textarea").focus();
			$(".textarea").append(uploadhtml);
			$('#progress').html("");
	 }
	 // 如果接口没有错误，必须要返回true，才不会终止上传循环
	 return true;
  }
});	


//动态生成的html里事件编写
$(document).on("click",".mes img",function (){
	$('.imgBox').html("<div class='enlargeImg_wrapper'></div>");
	var imgSrc = $(this).attr('src');
	//console.log(imgSrc);
	$(".enlargeImg_wrapper").css("background-image","url(" + encodeURI(imgSrc) + ")");
	$('.enlargeImg_wrapper').fadeIn(200);	

})

$('.imgBox').on('click','.enlargeImg_wrapper',function() {
	$('.enlargeImg_wrapper').fadeOut(200).remove();
	
})

//--------------------------------------------------------------------

$(document).ready(function () {
	var chatState = {
		transport: chattransport || 'websocket',
		pollUrl: chatpollurl || 'chatpoll.ashx',
		pollIntervalMs: parseInt(chatpollintervalms, 10) || 3000,
		websocketUrl: chatwebsocketurl || '',
		transportHint: chattransporthint || '',
		lastIndex: parseInt(chathistoryindex, 10) || 0,
		renderedIds: {},
		pendingKeys: {},
		pollTimer: null,
		wsFallbackTimer: null,
		fallbackActive: false,
		wsOpened: false
	};

    var hostip = location.hostname;
    if(serverip!=""){
        hostip=serverip;
    }
	updateStatus('connecting', chatinitialstatus || '正在连接服务器...', chatState.transport);

	//心跳检测
	var heartCheck = {
		timeout: 6000,        //6秒发一次心跳
		timeoutObj: null,
		serverTimeoutObj: null,
		reset: function(){
			clearTimeout(this.timeoutObj);
			clearTimeout(this.serverTimeoutObj);
			return this;
		},
		start: function(){
			var self = this;
			this.timeoutObj = setTimeout(function(){
				//这里发送一个心跳，后端收到后，返回一个心跳消息，
				//onmessage拿到返回的心跳就说明连接正常
				ws.send("ping");
				console.log("ping!")
				self.serverTimeoutObj = setTimeout(function(){//如果超过一定时间还没重置，说明后端主动断开了
					ws.close();     //如果onclose会执行reconnect，我们执行ws.close()就行了.如果直接执行reconnect 会触发onclose导致重连两次
				}, self.timeout)
			}, this.timeout)
		}
	}
	
	
	
	// ── 附件栏同步 ──
	// 右侧“附件管理”由服务端按当前学生的 Chatfile/{sid}/ 目录渲染，只列自己的文件；
	// 组员上传的附件靠聊天消息里的 Chatfile 链接补齐（自己的、组员的、历史记录共用 view()）
	var fileSeen = {};
	var FILE_IMG_EXT = "jpg,jpeg,png,gif";   // 与 DiskInfo 一致：图片直接在聊天区显示，不进附件栏

	function fileKey(url) {
		return String(url || "").replace(/^(\.\.\/|\/)+/, "").split("?")[0];
	}

	// 先把页面已渲染出来的附件登记掉，避免重复追加
	function seedFilePanel() {
		var links = document.querySelectorAll(".chat03_file ul li a[href]");
		for (var i = 0; i < links.length; i++) {
			fileSeen[fileKey(links[i].getAttribute("href"))] = 1;
		}
	}

	function syncFilePanel(word) {
		if (!word || word.indexOf("Chatfile/") < 0) {
			return;
		}
		var matches = String(word).match(/Chatfile\/[^\s"'<>()]+/g);
		if (!matches) {
			return;
		}
		for (var i = 0; i < matches.length; i++) {
			var key = fileKey(matches[i]);
			if (fileSeen[key]) {
				continue;
			}
			var fileName = key.substring(key.lastIndexOf("/") + 1);
			try { fileName = decodeURIComponent(fileName); } catch (e) { }
			var ext = fileName.substring(fileName.lastIndexOf(".") + 1).toLowerCase();
			fileSeen[key] = 1;
			if (FILE_IMG_EXT.indexOf(ext) > -1) {
				continue;
			}
			var shortName = fileName.split(".")[0];
			if (shortName.length > 6) {
				shortName = shortName.substring(0, 6);
			}
			$(".chat03_file ul").append(
				"<li><a href='javascript:;'><img src='../images/FileType/" + ext + ".gif' /></a>" +
				"<a href='../" + key + "' target='_blank'>" + shortName + "</a></li>");
		}
	}

	seedFilePanel();
	showhistory();
	if (chatState.transport === 'polling') {
		startPollingFallback(chatState.transportHint || '已启用兼容模式 — 自动刷新中');
	}
	else {
		connectWebSocket(hostip);
	}

	function showhistory(){
		if (historys != "") {
			var temphtml=$(".mes").html();
			var oldh=$(".mes").height();
			$(".mes").html("");
			var hs = decodeURIComponent(historys);
			//console.log(historys);
			console.log("开始加载聊天记录");
			var json = JSON.parse(hs);
			//console.log(json);
			for (h in json) {
				var msg = JSON.parse(json[h]);
				var idstr = msg[0];
				var textstr = msg[1];
				var snumstr = msg[2];
				var namestr = msg[3];
				var txtform = msg[4];
				var sgroupstr = msg[5];
				var talktimestr = msg[6];
				
				if (txtform == "chat") {
					if (sgroup == sgroupstr) {
						view(namestr, textstr,talktimestr);						
					}
				}
			}
			historys="";//清除历史记录
			console.log("聊天记录加载完毕");
			$(".mes").append(temphtml);
			$(".chat01_content").scrollTop($(".mes").height()+oldh);
		}
	}
	
	$(".chat02_title_t").click(function () {
		showhistory();
    });

	//上下线信息：txtform 用 presence-on / presence-off 标识，word 留空，
	//这样服务端不会写聊天记录、也不会触发敏感词告警
	var presenceSeen = {};                 // 学号 -> 最近一次收到其上线通知的时间
	var lastAnnounceAt = 0;                // 自己最近一次广播上线的时间
	var PRESENCE_HEARTBEAT_MS = 30000;     // 心跳间隔
	var PRESENCE_TTL_MS = 45000;           // 超过这个时间没收到心跳就判离线
	var PRESENCE_REANNOUNCE_GAP_MS = 3000; // 收到他人上线通知时，最短补发间隔（用于收敛）

	function sendPresence(txtform){
		if (!window.ws || window.ws.readyState !== WebSocket.OPEN) {
			return;
		}
		var dic = [];
		dic.push("");
		dic.push("");
		dic.push(snum);
		dic.push(sname);
		dic.push(txtform);
		dic.push(sgroup);
		dic.push("");
		try {
			window.ws.send(JSON.stringify(dic));
		} catch (e) {
			console.error('[presence] 发送失败', e);
		}
	}

	function announcePresence(minGapMs){
		var now = new Date().getTime();
		if (now - lastAnnounceAt < (minGapMs || 0)) {
			return;
		}
		lastAnnounceAt = now;
		sendPresence('presence-on');
	}

	// 更新成员行的小圆点与头像灰度：label/img 的 online|offline 类
	function setMemberOnline(snumValue, online){
		var key = String(snumValue == null ? '' : snumValue).replace(/^stu/, '');
		if (!key) {
			return;
		}
		var row = document.getElementById('stu' + key);
		if (!row) {
			return;
		}
		var label = row.getElementsByTagName('label')[0];
		var img = row.getElementsByTagName('img')[0];
		var cls = online ? 'online' : 'offline';
		if (label) { label.className = cls; }
		if (img) { img.className = cls; }
	}

	function markAllOffline(){
		presenceSeen = {};
		var rows = document.querySelectorAll('.chat03_content ul li');
		for (var i = 0; i < rows.length; i++) {
			var rowId = rows[i].id || '';
			if (rowId.indexOf('stu') === 0) {
				setMemberOnline(rowId.substring(3), false);
			}
		}
	}

    $(".chat02_bar li button").click(function () {
		$(".wl_faces_box").hide();
		var word=$(".textarea").html().trim();
		word = word.replace(/<div><br\s*\/?><\/div>/gi, '\n');
		word = word.replace(/<br\s*\/?>/gi, '\n');
		word = word.replace(/<div>/gi, '\n');
		word = word.replace(/<\/div>/gi, '');
		//console.log(word);
		if(word){
			//word=encodeURIComponent(word);
			var da = new Date;
			var talktime = da.toLocaleString();
			var localMessageKey = createMessageKey(sname, word, talktime);
			
			registerPendingMessage(localMessageKey);
			view(sname, word, talktime);

			var dic = [];
			dic.push(head);
			dic.push(word);
			dic.push(snum);
			dic.push(sname);
			dic.push("chat");
			dic.push(sgroup);
			dic.push(talktime);

			var dicstr = JSON.stringify(dic);
			if(isconneted){
				window.ws.send(dicstr);
				console.log(sname,"在线发送",talktime);
			}
			else{
				console.log(sname,"离线发送",talktime);
			}
			//保存到服务器
			var urls = 'savechat.ashx';
			var formData = new FormData();
			formData.append('dic', dicstr);
			$.ajax({
				url: urls,
				type: 'POST',
				cache: false,
				data: formData,
				processData: false,
				contentType: false
			}).done(function (res) {
				try {
					var saveResult = typeof res === 'string' ? JSON.parse(res) : res;
					if (saveResult && saveResult.muted) {
						// 已被老师禁言：服务端没有保存，撤销本地已显示的那条消息
						$(".mes .message").last().remove();
						clearPendingMessage(localMessageKey);
						updateStatus('muted', '本组已被老师禁言，暂时不能发言');
						if (!window.__muteNotified) {
							window.__muteNotified = true;
							alert('本组已被老师禁言，暂时不能发送消息。');
						}
						return;
					}
					window.__muteNotified = false;
					if (saveResult && saveResult.index) {
						registerRenderedMessage(saveResult.index);
						clearPendingMessage(localMessageKey);
						chatState.lastIndex = Math.max(chatState.lastIndex, parseInt(saveResult.index, 10) || 0);
					}
				} catch (e) {
					console.warn('[chat] 保存响应解析失败', e);
				}
				voiceplay();
			});
		}
    });

    function view(user, word,talktime, messageId) {
        syncFilePanel(word);
        if (messageId && hasRenderedMessage(messageId)) {
            return;
        }

		var messageKey = createMessageKey(user, word, talktime);
		if (messageId && hasPendingMessage(messageKey)) {
			registerRenderedMessage(messageId);
			clearPendingMessage(messageKey);
			return;
		}

        var g = word;
        var selfClass = (user === sname) ? ' self' : '';
        var i = "<div class='message clearfix" + selfClass + "'>" + "<div class='wrap-text'>" + "<span class='name' >" + user + " </span><span class='time' >" + talktime + "</span>" + "<div>" + g + "</div>" + "</div>" + "</div>";
        if( null != g && "" != g ){
			if (messageId) {
				registerRenderedMessage(messageId);
			}
            $(".mes").append(i), $(".chat01_content").scrollTop($(".mes").height()), $(".textarea").text(""), message()
        }
    }

	function connectWebSocket(host) {
		var wsurl = chatState.websocketUrl;
		if (!wsurl) {
			wsurl = 'ws://' + host + ':8188/';
		}

		try {
			window.ws = new WebSocket(wsurl);
			console.log(wsurl);
		} catch (e) {
			console.error('[WS] 创建失败', e);
			startPollingFallback('实时连接不可用，已切换到兼容模式');
			return;
		}

		chatState.wsFallbackTimer = setTimeout(function () {
			if (!chatState.wsOpened) {
				startPollingFallback('实时连接超时，已切换到兼容模式');
			}
		}, 4000);

		window.ws.addEventListener('open', function () {
			console.log('[WS] onopen 触发');
			clearWebSocketFallbackTimer();
			chatState.wsOpened = true;
			updateStatus('connected', '当前连接稳定，可实时接收组内消息。', 'websocket');
			isconneted = true;

			try {
				markSelfOnlineAndAnnounce();
			} catch (e) {
				console.error('[WS] onopen 注册失败:', e);
			}
		});

		window.ws.addEventListener('message', function (evt) {
			try {
				var msg = JSON.parse(evt.data);
				var txtform = msg[4];

				// 上下线通知：不进入聊天区，只更新成员行状态
				if (txtform === 'presence-on' || txtform === 'presence-off') {
					var psnum = msg[2];
					if (txtform === 'presence-on') {
						if (String(psnum) !== String(snum)) {
							presenceSeen[psnum] = new Date().getTime();
							setMemberOnline(psnum, true);
							// 对方可能没收到我的上线广播（双方几乎同时打开），隔一小段时间补发一次
							announcePresence(PRESENCE_REANNOUNCE_GAP_MS);
						}
					} else {
						delete presenceSeen[psnum];
						setMemberOnline(psnum, false);
					}
					return;
				}

				if (txtform != 'chat') {
					// 老师禁言/解禁提示：只更新状态条，不进聊天区
					if (txtform === 'mute-notice') {
						updateStatus('muted', msg[1] || '本组已被老师禁言');
					}
					// 老师换学案上课或清空了本课记录：刷新页面进入新的聊天分组，避免停留在上一节
					else if (txtform === 'reload-notice') {
						if (window.__reloading) return;
						window.__reloading = true;
						alert(msg[1] || '老师已开始新的一课，聊天窗口将自动刷新。');
						location.reload();
					}
					return;
				}
				var textstr = msg[1];
				var snumstr = msg[2];
				var namestr = msg[3];
				var sgroupstr = msg[5];
				var talktimestr = msg[6];

				if (sgroup == sgroupstr) {
					view(namestr, textstr, talktimestr);
					presenceSeen[snumstr] = new Date().getTime();
					setMemberOnline(snumstr, true);
				} else {
					if (snum.charAt(0) == 's') {
						view(namestr, textstr, talktimestr);
					}
				}
			} catch (e) {
				console.error('[WS] 消息解析失败', e);
			}
		});

		// 自己这一侧的连接断开时，同伴状态无法再确认，全部置为离线
		window.ws.addEventListener('close', function (e) {
			console.log('[WS] onclose 触发, code:', e.code);
			isconneted = false;
			markAllOffline();
			if (!chatState.fallbackActive) {
				startPollingFallback('实时连接已断开，已切换到兼容模式');
			}
		});

		window.ws.addEventListener('error', function (e) {
			console.error('[WS] onerror 触发');
			if (!chatState.fallbackActive) {
				startPollingFallback('实时连接失败，已切换到兼容模式');
			}
		});

		var statusPoll = setInterval(function () {
			if (!window.ws) {
				clearInterval(statusPoll);
				return;
			}

			var rs = window.ws.readyState;
			if (rs === WebSocket.OPEN && !isconneted) {
				console.log('[WS] 轮询检测到 readyState=OPEN，补触发连接逻辑');
				updateStatus('connected', '当前连接稳定，可实时接收组内消息。', 'websocket');
				isconneted = true;
				chatState.wsOpened = true;
				clearWebSocketFallbackTimer();
				try {
					markSelfOnlineAndAnnounce();
				} catch (e) {
					console.error(e);
				}
			}

			if (rs === WebSocket.CLOSED || chatState.fallbackActive) {
				clearInterval(statusPoll);
			}
		}, 1000);

		// 在线心跳：定期续期自己的在线状态，并把长时间没心跳的同伴置为离线
		var presencePoll = setInterval(function () {
			if (chatState.fallbackActive) {
				clearInterval(presencePoll);
				return;
			}
			if (isconneted) {
				announcePresence(PRESENCE_HEARTBEAT_MS);
			}
			var now = new Date().getTime();
			for (var key in presenceSeen) {
				if (now - presenceSeen[key] > PRESENCE_TTL_MS) {
					delete presenceSeen[key];
					setMemberOnline(key, false);
				}
			}
		}, 10000);

		// 关闭聊天窗/离开页面时广播下线，让同组同学立即看到离线
		function notifyPresenceOff(){
			sendPresence('presence-off');
		}
		window.addEventListener('pagehide', notifyPresenceOff);
		window.addEventListener('beforeunload', notifyPresenceOff);
	}

	function markSelfOnlineAndAnnounce(){
		setMemberOnline(snum, true);
		announcePresence(PRESENCE_REANNOUNCE_GAP_MS);
	}

	function startPollingFallback(reason) {
		if (chatState.fallbackActive) {
			return;
		}

		chatState.fallbackActive = true;
		isconneted = false;
		clearWebSocketFallbackTimer();
		updateStatus('fallback', reason || chatState.transportHint || '已启用兼容模式 — 自动刷新中', 'polling');

		// 兼容模式收不到上下线通知，只能按未知处理
		markAllOffline();

		if (window.ws && window.ws.readyState === WebSocket.OPEN) {
			try {
				window.ws.close();
			} catch (e) {}
		}

		pollMessages();
		chatState.pollTimer = setInterval(pollMessages, chatState.pollIntervalMs);
	}

	function pollMessages() {
		$.getJSON(chatState.pollUrl, {
			since: chatState.lastIndex,
			max: 30,
			_: new Date().getTime()
		}).done(function (res) {
			var items = res && res.items ? res.items : [];
			for (var idx = 0; idx < items.length; idx++) {
				var item = items[idx];
				view(item.sname, item.word, item.talktime, item.index);
			}

			if (res && typeof res.lastIndex !== 'undefined') {
				chatState.lastIndex = Math.max(chatState.lastIndex, parseInt(res.lastIndex, 10) || 0);
			}
		}).fail(function () {
			updateStatus('disconnected', '兼容模式拉取失败，当前仍处于 HTTPS 轮询链路，请检查网络后刷新。', 'polling');
		});
	}

	function clearWebSocketFallbackTimer() {
		if (chatState.wsFallbackTimer) {
			clearTimeout(chatState.wsFallbackTimer);
			chatState.wsFallbackTimer = null;
		}
	}

	function hasRenderedMessage(messageId) {
		return !!chatState.renderedIds['m' + messageId];
	}

	function registerRenderedMessage(messageId) {
		chatState.renderedIds['m' + messageId] = true;
	}

	function hasPendingMessage(messageKey) {
		return !!chatState.pendingKeys[messageKey];
	}

	function registerPendingMessage(messageKey) {
		chatState.pendingKeys[messageKey] = true;
	}

	function clearPendingMessage(messageKey) {
		delete chatState.pendingKeys[messageKey];
	}

	function createMessageKey(user, word, talktime) {
		return [user || '', word || '', talktime || ''].join('||');
	}
	
	$(".wl_emo_main").dblclick(function(){
		var selection=window.getSelection();
		var range  = selection.getRangeAt(0);
		var txt =selection.toString().trim();
		if(txt!=""){
			let span = document.createElement('span');
			span.style.fontSize ="24px";
			span.append(txt);			
			$(".textarea").append(span);
			$(".textarea").append("&nbsp;");
			//console.log(span) ;
			// 必须隐藏整个面板：隐藏 .wl_emo_main 会让内容区永久 display:none，
			// 面板只剩白底，且再也无法双击选择第二个表情
			$(".wl_emo_box").hide();
		}		
	}),
	
	$(".textarea").mouseup(function(){
		var selection=window.getSelection();
		var range  = selection.getRangeAt(0);
		var txt =selection.toString();
		if(txt!=""){
			//console.log(txt) ;文字选中处理
			/*
			const docObj = range.extractContents();						
			let span = document.createElement('span');
			span.style.color = 'white' ;
			span.style.backgroundColor = '#0066cc' ;
			span.style.fontSize ="large";
			span.appendChild(docObj);
			range.insertNode(span);
			*/
		}
	}),		
    $(".chat03_title_t").click(function () {
        $(".chat03_content").slideDown();
        $(".chat03_file").slideUp();
    }),
    $(".chat03_title_f").click(function () {
        $(".chat03_content").slideUp ();
        $(".chat03_file").slideDown();
    }),
	
    $(".close_btn").click(function () {
        $(".chatBox").hide()
    }),
    $(".chat03_content li").mouseover(function () {
        $(this).addClass("hover").siblings().removeClass("hover")
    }).mouseout(function () {
        $(this).removeClass("hover").siblings().removeClass("hover")
    }),
    $(".chat03_content li").click(function () {
        $(this).addClass("choosed").siblings().removeClass("choosed")
    }),
    $(".ctb01").mouseover(function () {
        $(".wl_faces_box").show()
    }).mouseout(function () {
        $(".wl_faces_box").hide()
    }),
    $(".wl_faces_box").mouseover(function () {
        $(".wl_faces_box").show()
    }),
	$(".textarea").mouseover(function () {
        $(".wl_faces_box").hide()
		$(".wl_emo_box").hide();
    }),
    $(".wl_faces_close").click(function () {
        $(".wl_faces_box").hide()
    }),
    $(".wl_faces_main img").click(function () {
		var facehtml=$(this).prop('outerHTML');
        $(".textarea").append(facehtml);		
        $(".wl_faces_box").hide();
    }),
	 $(".ctb011").mouseover(function () {
        $(".wl_emo_box").show()
    }).mouseout(function () {
        $(".wl_emo_box").hide()
    }),
    $(".wl_emo_box").mouseover(function () {
        $(".wl_emo_box").show()
    }),
	//onmouseout
	
	$(".wl_emo_main").load("../code/imgchat/emo.html");
	
	
    document.onkeydown = function (a) {
        var b = document.all ? window.event : a;
        return 13 == b.keyCode && b.ctrlKey? ($(".chat02_bar img").click(), !1) : void 0
    },
    $.fn.setCursorPosition = function (a) {
        return 0 == this.lengh ? this : $(this).setSelection(a, a)
    },
    $.fn.setSelection = function (a, b) {
        if (0 == this.lengh)
            return this;
        if (input = this[0], input.createTextRange) {
            var c = input.createTextRange();
            c.collapse(!0),
            c.moveEnd("character", b),
            c.moveStart("character", a),
            c.select()
        } else
            input.setSelectionRange && (input.focus(), input.setSelectionRange(a, b));
        return this
    },
    $.fn.focusEnd = function () {
        this.setCursorPosition(this.val().length)
    }

// 更新连接状态指示条
function updateStatus(state, text) {
    var bar = document.getElementById('chatStatusBar');
    if (!bar) return;
    var mode = arguments.length > 2 && arguments[2] ? arguments[2] : chattransport;
    var modeLabel = mode === 'polling' ? '兼容模式 · HTTPS 轮询' : (chattransportlabel || '实时模式 · WebSocket');
    var modeEl = document.getElementById('chatStatusMode');
    var textEl = document.getElementById('chatStatusText');
    if (modeEl) {
        modeEl.textContent = modeLabel;
    }
    if (textEl) {
        textEl.textContent = text;
    }
    else {
        bar.textContent = text;
    }
    bar.setAttribute('data-mode', mode);
    bar.className = 'chat-status chat-status--' + state;
}

}), function (a) {
    a.extend({
        blinkTitle: {
            show: function () {
                var a = 0,
                b = document.title;
                if (-1 == document.title.indexOf("\u3010"))
                    var c = setInterval(function () {
                        a++,
                        3 == a && (a = 1),
                        1 == a && (document.title = "\u3010\u3000\u3000\u3000\u3011" + b),
                        2 == a && (document.title = "\u3010\u65b0\u6d88\u606f\u3011" + b)
                    }, 500);
                return [c, b]
            },
            clear: function (a) {
                a && (clearInterval(a[0]), document.title = a[1])
            }
        }
    })
}
(jQuery);
