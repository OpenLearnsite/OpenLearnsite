var ContentRenderer = (function() {
    var config = {
        iframeSandbox: 'allow-scripts allow-same-origin allow-forms allow-popups allow-downloads allow-modals allow-pointer-lock',
        minIframeHeight: 200,
        maxIframeHeight: 2000,
        resizeDebounce: 150,
        preserveScrollPosition: true,
        enableProgressMemory: true,
        progressStoragePrefix: 'cr_progress_',
        progressAutoSaveInterval: 30000,
        detectionPatterns: {
            interactive: [
                /<script[\s>]/i,
                /\bon\w+\s*=/i,
                /addEventListener/i,
                /javascript:/i,
                /<input\s[^>]*type=["']?(radio|checkbox|button|submit|reset)/i,
                /<button/i,
                /<form/i,
                /<select/i,
                /<textarea/i,
                /document\.(write|getElementById|querySelector)/i,
                /window\.(onload|onclick)/i,
                /function\s*\(/i,
                /=>\s*\{/i
            ],
            quiz: [
                /单选|多选|判断|填空|选择|答案|分数|得分|quiz|exam|test/i,
                /question|option|answer|score/i,
                /checkAnswer|showResult|calculateScore|submitQuiz/i
            ],
            richMedia: [
                /<video[\s>]/i,
                /<audio[\s>]/i,
                /<canvas[\s>]/i,
                /<svg[\s>]/i,
                /embed|object|applet/i
            ]
        }
    };

    var state = {
        activeIframes: new Map(),
        resizeObservers: new Map(),
        isInitialized: false,
        scrollManager: {
            savedPosition: 0,
            isRestoring: false,
            lastAdjustTime: 0,
            adjustThrottle: 100,
            isLocked: false,
            lockTimeout: null,
            pendingRestore: null,
            lastKnownPosition: 0
        }
    };

    var ScrollPositionManager = {
        save: function(force) {
            if (!config.preserveScrollPosition) return;
            
            var currentPos = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
            
            if (currentPos > 0 || force) {
                state.scrollManager.savedPosition = currentPos;
                state.scrollManager.lastKnownPosition = currentPos;
                
                console.log('📍 ContentRenderer: 保存滚动位置', state.scrollManager.savedPosition);
            }
        },

        restore: function(delay) {
            if (!config.preserveScrollPosition) return;
            if (state.scrollManager.isLocked) {
                console.log('🔒 滚动位置恢复被锁定');
                return;
            }
            if (state.scrollManager.isRestoring) {
                console.log('🔄 正在恢复中，跳过');
                return;
            }
            if (state.scrollManager.savedPosition <= 0) return;

            var targetPos = state.scrollManager.savedPosition;
            
            var currentPos = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
            
            if (Math.abs(currentPos - targetPos) < 10) {
                console.log('📍 滚动位置已在目标附近，无需恢复');
                return;
            }

            state.scrollManager.isRestoring = true;

            var restoreFunc = function() {
                try {
                    var current = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
                    
                    if (Math.abs(current - targetPos) >= 10) {
                        window.scrollTo(0, targetPos);
                        console.log('📍 ContentRenderer: 恢复滚动位置到', targetPos);
                    }
                } catch (e) {
                    console.warn('📍 ContentRenderer: 滚动恢复失败', e);
                } finally {
                    state.scrollManager.isRestoring = false;
                }
            };

            if (delay && delay > 0) {
                state.scrollManager.pendingRestore = setTimeout(restoreFunc, delay);
            } else {
                requestAnimationFrame(restoreFunc);
            }
        },

        shouldAdjust: function() {
            if (state.scrollManager.isLocked) {
                return false;
            }
            
            var now = Date.now();
            var timeSinceLastAdjust = now - state.scrollManager.lastAdjustTime;
            
            if (timeSinceLastAdjust < state.scrollManager.adjustThrottle) {
                return false;
            }
            
            state.scrollManager.lastAdjustTime = now;
            return true;
        },

        lock: function(duration) {
            state.scrollManager.isLocked = true;
            
            if (state.scrollManager.lockTimeout) {
                clearTimeout(state.scrollManager.lockTimeout);
            }
            
            state.scrollManager.lockTimeout = setTimeout(function() {
                state.scrollManager.isLocked = false;
                console.log('🔓 滚动位置锁定解除');
            }, duration || 1000);
            
            console.log('🔒 滚动位置锁定', duration ? duration + 'ms' : '默认');
        },

        unlock: function() {
            state.scrollManager.isLocked = false;
            
            if (state.scrollManager.lockTimeout) {
                clearTimeout(state.scrollManager.lockTimeout);
                state.scrollManager.lockTimeout = null;
            }
            
            console.log('🔓 手动解除滚动位置锁定');
        },

        updateLastKnownPosition: function() {
            state.scrollManager.lastKnownPosition = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;
        },

        getStatus: function() {
            return {
                savedPosition: state.scrollManager.savedPosition,
                lastKnownPosition: state.scrollManager.lastKnownPosition,
                isLocked: state.scrollManager.isLocked,
                isRestoring: state.scrollManager.isRestoring,
                lastAdjustTime: state.scrollManager.lastAdjustTime
            };
        }
    };

    function detectContentType(content) {
        if (!content || typeof content !== 'string') {
            return { type: 'empty', confidence: 0 };
        }

        var result = {
            type: 'static',
            confidence: 0,
            reasons: []
        };

        var patterns = config.detectionPatterns;

        for (var i = 0; i < patterns.interactive.length; i++) {
            if (patterns.interactive[i].test(content)) {
                result.confidence += 25;
                result.reasons.push('interactive:' + i);
            }
        }

        for (var j = 0; j < patterns.quiz.length; j++) {
            if (patterns.quiz[j].test(content)) {
                result.confidence += 20;
                result.reasons.push('quiz:' + j);
            }
        }

        for (var k = 0; k < patterns.richMedia.length; k++) {
            if (patterns.richMedia[k].test(content)) {
                result.confidence += 15;
                result.reasons.push('richMedia:' + k);
            }
        }

        if (result.confidence >= 40) {
            result.type = 'interactive';
        } else if (result.confidence > 0 && result.confidence < 40) {
            result.type = 'semi-interactive';
        } else if (/^#{1,6}\s/m.test(content) || /```/.test(content)) {
            result.type = 'markdown';
        }

        return result;
    }

    function createIframeWrapper(content, options) {
        options = options || {};
        
        var wrapper = document.createElement('div');
        wrapper.className = 'content-renderer-iframe-wrapper';
        wrapper.setAttribute('data-renderer-type', 'iframe');

        var toolbar = document.createElement('div');
        toolbar.className = 'content-renderer-toolbar';
        toolbar.innerHTML = 
            '<span class="content-renderer-badge" title="交互式内容">🎮 交互模式</span>' +
            '<button type="button" class="content-renderer-btn refresh-btn" title="刷新内容" onclick="ContentRenderer.refreshIframe(this)">🔄</button>' +
            '<button type="button" class="content-renderer-btn fullscreen-btn" title="全屏显示" onclick="ContentRenderer.toggleFullscreen(this)">⛶</button>' +
            '<button type="button" class="content-renderer-btn open-new-tab" title="在新标签页打开" onclick="ContentRenderer.openInNewTab(this)">🔗</button>';

        var iframeContainer = document.createElement('div');
        iframeContainer.className = 'content-renderer-iframe-container';

        var iframe = document.createElement('iframe');
        iframe.className = 'content-renderer-iframe';
        iframe.sandbox = config.iframeSandbox;
        iframe.referrerPolicy = 'no-referrer-when-downgrade';
        iframe.loading = 'lazy';

        var enhancedHTML = enhanceInteractiveHTML(content);

        try {
            iframe.srcdoc = enhancedHTML;
        } catch (e) {
            console.warn('ContentRenderer: srcdoc 设置失败，尝试使用 blob URL', e);
            var blob = new Blob([enhancedHTML], { type: 'text/html;charset=utf-8' });
            iframe.src = URL.createObjectURL(blob);
            wrapper.dataset.blobUrl = iframe.src;
        }

        iframeContainer.appendChild(iframe);
        wrapper.appendChild(toolbar);
        wrapper.appendChild(iframeContainer);

        var iframeId = 'iframe_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
        wrapper.dataset.iframeId = iframeId;
        state.activeIframes.set(iframeId, {
            element: iframe,
            wrapper: wrapper,
            originalContent: content,
            options: options
        });

        setupIframeCommunication(iframe, iframeId);
        setupAutoResize(iframe, wrapper);

        return wrapper;
    }

    function enhanceInteractiveHTML(html) {
        var baseCSS = `
            <style>
                * { box-sizing: border-box; }
                body {
                    margin: 0;
                    padding: 20px;
                    font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif;
                    line-height: 1.6;
                    color: #333;
                    background: #fff;
                    overflow-x: hidden;
                }
                img { max-width: 100%; height: auto; }
                table { border-collapse: collapse; width: 100%; margin: 10px 0; }
                th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                th { background-color: #f5f5f5; }
                input[type="text"], input[type="number"], textarea, select {
                    padding: 8px 12px;
                    border: 1px solid #ccc;
                    border-radius: 4px;
                    font-size: 14px;
                    margin: 4px 0;
                }
                button, input[type="button"], input[type="submit"] {
                    padding: 10px 20px;
                    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                    color: white;
                    border: none;
                    border-radius: 6px;
                    cursor: pointer;
                    font-size: 14px;
                    font-weight: 500;
                    transition: transform 0.2s, box-shadow 0.2s;
                    margin: 4px;
                }
                button:hover, input[type="button"]:hover, input[type="submit"]:hover {
                    transform: translateY(-2px);
                    box-shadow: 0 5px 15px rgba(102, 126, 234, 0.4);
                }
                input[type="radio"], input[type="checkbox"] {
                    margin-right: 6px;
                    cursor: pointer;
                    width: 18px;
                    height: 18px;
                }
                .correct { color: #28a745; font-weight: bold; }
                .incorrect { color: #dc3545; font-weight: bold; }
                .score-display {
                    position: fixed;
                    top: 20px;
                    right: 20px;
                    background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
                    color: white;
                    padding: 15px 25px;
                    border-radius: 12px;
                    box-shadow: 0 10px 30px rgba(17, 153, 142, 0.3);
                    z-index: 9999;
                    font-size: 16px;
                    font-weight: bold;
                    animation: slideIn 0.3s ease-out;
                }
                @keyframes slideIn {
                    from { transform: translateX(100%); opacity: 0; }
                    to { transform: translateX(0); opacity: 1; }
                }
                .feedback-modal {
                    position: fixed;
                    top: 50%;
                    left: 50%;
                    transform: translate(-50%, -50%);
                    background: white;
                    padding: 30px;
                    border-radius: 16px;
                    box-shadow: 0 20px 60px rgba(0,0,0,0.3);
                    z-index: 10000;
                    max-width: 500px;
                    width: 90%;
                    animation: popIn 0.3s ease-out;
                }
                @keyframes popIn {
                    from { transform: translate(-50%, -50%) scale(0.9); opacity: 0; }
                    to { transform: translate(-50%, -50%) scale(1); opacity: 1; }
                }
                .overlay {
                    position: fixed;
                    top: 0;
                    left: 0;
                    width: 100%;
                    height: 100%;
                    background: rgba(0,0,0,0.5);
                    z-index: 9999;
                }
            </style>
        `;

        var helperJS = `
            <script>
                (function() {
                    var lastNotifiedHeight = 0;
                    var notifyThrottle = 200;
                    var lastNotifyTime = 0;
                    var isInitialLoad = true;

                    window.parentContentRenderer = {
                        postMessage: function(msg) {
                            window.parent.postMessage({
                                type: 'contentRenderer',
                                iframeId: window.name,
                                data: msg
                            }, '*');
                        },
                        notifyHeightChange: function(force) {
                            if (typeof force === 'undefined') force = false;

                            var now = Date.now();
                            var timeSinceLastNotify = now - lastNotifyTime;

                            if (!force && timeSinceLastNotify < notifyThrottle) {
                                return;
                            }

                            var height = Math.max(
                                document.body.scrollHeight,
                                document.documentElement.scrollHeight,
                                document.body.offsetHeight,
                                document.documentElement.offsetHeight,
                                document.body.clientHeight,
                                document.documentElement.clientHeight
                            );

                            if (!force && Math.abs(height - lastNotifiedHeight) < 5) {
                                return;
                            }

                            lastNotifyTime = now;
                            lastNotifiedHeight = height;

                            this.postMessage({ action: 'resize', height: height });
                        },
                        showScore: function(score, total, details) {
                            this.postMessage({ action: 'showScore', score: score, total: total, details: details });
                        },
                        showAlert: function(message, type) {
                            this.postMessage({ action: 'showAlert', message: message, type: type || 'info' });
                        },
                        lockScroll: function(duration) {
                            this.postMessage({ action: 'lockScroll', duration: duration });
                        },
                        unlockScroll: function() {
                            this.postMessage({ action: 'unlockScroll' });
                        }
                    };

                    var observer = new MutationObserver(function(mutations) {
                        var shouldNotify = mutations.some(function(mutation) {
                            return mutation.addedNodes.length > 0 || 
                                   mutation.removedNodes.length > 0 ||
                                   (mutation.type === 'attributes' && 
                                    mutation.attributeName === 'style' &&
                                    mutation.target === document.body);
                        });

                        if (shouldNotify) {
                            if (isInitialLoad) {
                                window.parentContentRenderer.notifyHeightChange(true);
                            } else {
                                setTimeout(function() {
                                    window.parentContentRenderer.notifyHeightChange(false);
                                }, 150);
                            }
                        }
                    });
                    
                    observer.observe(document.body, { 
                        childList: true, 
                        subtree: true, 
                        attributes: true, 
                        attributeFilter: ['style', 'class'] 
                    });

                    document.addEventListener('click', function(e) {
                        var target = e.target;
                        
                        var isButton = target.tagName === 'BUTTON' || 
                                      target.type === 'button' || 
                                      target.type === 'submit' ||
                                      target.getAttribute('role') === 'button';
                        
                        var isInput = target.tagName === 'INPUT' && 
                                     (target.type === 'radio' || target.type === 'checkbox');
                        
                        if (isButton) {
                            window.parentContentRenderer.lockScroll();
                        }

                        setTimeout(function() {
                            window.parentContentRenderer.notifyHeightChange(true);
                            
                            if (isButton) {
                                setTimeout(function() {
                                    window.parentContentRenderer.unlockScroll();
                                }, 800);
                            }
                        }, 200);
                    });

                    window.addEventListener('load', function() {
                        isInitialLoad = true;
                        
                        setTimeout(function() {
                            window.parentContentRenderer.notifyHeightChange(true);
                            isInitialLoad = false;
                        }, 400);
                        
                        setTimeout(function() {
                            isInitialLoad = false;
                        }, 1500);
                    });

                    var originalAlert = window.alert;
                    window.alert = function(msg) {
                        window.parentContentRenderer.showAlert(String(msg), 'alert');
                    };

                    var originalConfirm = window.confirm;
                    window.confirm = function(msg) {
                        return originalConfirm.call(window, msg);
                    };
                })();
            <\/script>
        `;

        if (/<!DOCTYPE/i.test(html) || /<html[\s>]/i.test(html)) {
            html = html.replace(/<\/head>/i, baseCSS + '$&');
            html = html.replace(/<\/body>/i, helperJS + '$&');
        } else {
            html = '<!DOCTYPE html><html><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width, initial-scale=1.0">' +
                   baseCSS + '</head><body>' + html + helperJS + '</body></html>';
        }

        return html;
    }

    function setupIframeCommunication(iframe, iframeId) {
        iframe.name = iframeId;
        
        window.addEventListener('message', function handler(event) {
            if (event.data && event.data.type === 'contentRenderer' && event.data.iframeId === iframeId) {
                handleIframeMessage(event.data, iframeId);
            }
        });
    }

    function handleIframeMessage(data, iframeId) {
        var iframeState = state.activeIframes.get(iframeId);
        if (!iframeState) return;

        switch (data.action) {
            case 'resize':
                adjustIframeHeight(iframeState.element, iframeState.wrapper, data.height);
                break;
            case 'showScore':
                showScoreNotification(data.score, data.total, data.details);
                break;
            case 'showAlert':
                showCustomAlert(data.message, data.type);
                break;
            case 'lockScroll':
                ScrollPositionManager.lock(data.duration || 1000);
                break;
            case 'unlockScroll':
                ScrollPositionManager.unlock();
                break;
        }
    }

    function setupAutoResize(iframe, wrapper) {
        var debounceTimer = null;
        var isInitialLoad = true;
        var stableCount = 0;
        var lastHeight = 0;

        var resizeHandler = function(force) {
            if (debounceTimer) clearTimeout(debounceTimer);
            debounceTimer = setTimeout(function() {
                try {
                    var iframeDoc = iframe.contentDocument || iframe.contentWindow.document;
                    if (iframeDoc && iframeDoc.body) {
                        var height = Math.max(
                            iframeDoc.body.scrollHeight,
                            iframeDoc.documentElement.scrollHeight,
                            iframeDoc.body.offsetHeight,
                            iframeDoc.documentElement.offsetHeight
                        );

                        if (!force && Math.abs(height - lastHeight) < 3) {
                            if (isInitialLoad) {
                                stableCount++;
                                if (stableCount >= 2) {
                                    isInitialLoad = false;
                                }
                            }
                            return;
                        }

                        lastHeight = height;
                        adjustIframeHeight(iframe, wrapper, height);
                    }
                } catch (e) {
                    console.warn('ContentRenderer: 无法访问 iframe 内容进行高度调整（跨域限制）');
                }
            }, config.resizeDebounce);
        };

        iframe.addEventListener('load', function() {
            ScrollPositionManager.save();
            
            resizeHandler(true);

            if (isInitialLoad) {
                var retryCount = 0;
                var retryInterval = setInterval(function() {
                    resizeHandler(true);
                    retryCount++;
                    
                    if (retryCount >= 3) {
                        clearInterval(retryInterval);
                        isInitialLoad = false;
                        
                        setTimeout(function() {
                            ScrollPositionManager.restore(100);
                        }, 200);
                    }
                }, 600);
                
                setTimeout(function() { 
                    clearInterval(retryInterval); 
                    isInitialLoad = false;
                    ScrollPositionManager.restore(100);
                }, 2500);
            }
        });

        document.addEventListener('click', function(e) {
            if (iframe && iframe.contains(e.target)) {
                return;
            }

            if (wrapper && wrapper.contains(e.target)) {
                return;
            }

            setTimeout(function() {
                resizeHandler(false);
            }, 300);
        });
    }

    function adjustIframeHeight(iframe, wrapper, height) {
        if (!height || isNaN(height)) return;

        if (!ScrollPositionManager.shouldAdjust()) {
            return;
        }

        var currentHeight = parseInt(iframe.style.height) || 0;
        
        if (Math.abs(currentHeight - height) < 5) {
            return;
        }

        ScrollPositionManager.save();

        height = Math.max(config.minIframeHeight, Math.min(height, config.maxIframeHeight));
        
        iframe.style.height = height + 'px';
        
        if (wrapper) {
            wrapper.style.minHeight = (height + 60) + 'px';
        }

        ScrollPositionManager.restore(50);
    }

    function showScoreNotification(score, total, details) {
        var existing = document.querySelector('.renderer-score-notification');
        if (existing) existing.remove();

        var notification = document.createElement('div');
        notification.className = 'renderer-score-notification';
        notification.innerHTML = 
            '<div class="notification-content">' +
                '<div class="notification-icon">🏆</div>' +
                '<div class="notification-text">' +
                    '<div class="notification-title">答题完成！</div>' +
                    '<div class="notification-score">' + score + ' / ' + total + ' 分</div>' +
                    (details ? '<div class="notification-details">' + details + '</div>' : '') +
                '</div>' +
                '<button class="notification-close" onclick="this.parentElement.parentElement.remove()">✕</button>' +
            '</div>';

        document.body.appendChild(notification);
        
        setTimeout(function() {
            notification.classList.add('show');
        }, 10);
    }

    function showCustomAlert(message, type) {
        var overlay = document.createElement('div');
        overlay.className = 'renderer-alert-overlay';

        var modal = document.createElement('div');
        modal.className = 'renderer-alert-modal renderer-alert-' + (type || 'info');
        modal.innerHTML = 
            '<div class="alert-content">' +
                '<div class="alert-icon">' + (type === 'error' ? '❌' : type === 'success' ? '✅' : 'ℹ️') + '</div>' +
                '<div class="alert-message">' + message + '</div>' +
                '<button class="alert-close-btn" onclick="this.closest(\'.renderer-alert-overlay\').remove()">确定</button>' +
            '</div>';

        overlay.appendChild(modal);
        document.body.appendChild(overlay);

        overlay.addEventListener('click', function(e) {
            if (e.target === overlay) overlay.remove();
        });
    }

    function renderStaticContent(content, container) {
        container.innerHTML = content;
        return true;
    }

    function renderMarkdownContent(content, container) {
        if (typeof marked !== 'undefined') {
            container.innerHTML = marked.parse(content);
        } else {
            container.innerHTML = content.replace(/\n/g, '<br>');
        }
        
        if (typeof hljs !== 'undefined') {
            container.querySelectorAll('pre code').forEach(function(block) {
                hljs.highlightElement(block);
            });
        }
        
        return true;
    }

    return {
        init: function(options) {
            if (state.isInitialized) return this;
            
            config = Object.assign(config, options || {});
            state.isInitialized = true;

            this.injectStyles();

            console.log('✅ ContentRenderer 初始化完成');
            return this;
        },

        injectStyles: function() {
            if (document.getElementById('content-renderer-styles')) return;

            var css = document.createElement('style');
            css.id = 'content-renderer-styles';
            css.textContent = `
                .content-renderer-iframe-wrapper {
                    position: relative;
                    border: 2px solid #e2e8f0;
                    border-radius: 12px;
                    overflow: hidden;
                    background: #ffffff;
                    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
                    margin: 16px 0;
                    transition: all 0.3s ease;
                }
                
                .content-renderer-iframe-wrapper:hover {
                    box-shadow: 0 8px 24px rgba(102, 126, 234, 0.15);
                    border-color: #667eea;
                }
                
                .content-renderer-toolbar {
                    display: flex;
                    align-items: center;
                    justify-content: space-between;
                    padding: 10px 16px;
                    background: linear-gradient(135deg, #f8fafc 0%, #e2e8f0 100%);
                    border-bottom: 1px solid #e2e8f0;
                    min-height: 44px;
                }
                
                .content-renderer-badge {
                    display: inline-flex;
                    align-items: center;
                    gap: 6px;
                    padding: 4px 12px;
                    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                    color: white;
                    border-radius: 20px;
                    font-size: 13px;
                    font-weight: 600;
                }
                
                .content-renderer-btn {
                    display: inline-flex;
                    align-items: center;
                    justify-content: center;
                    width: 32px;
                    height: 32px;
                    border: none;
                    background: transparent;
                    border-radius: 6px;
                    cursor: pointer;
                    font-size: 16px;
                    transition: all 0.2s;
                }
                
                .content-renderer-btn:hover {
                    background: rgba(102, 126, 234, 0.15);
                    transform: scale(1.1);
                }
                
                .content-renderer-iframe-container {
                    position: relative;
                    width: 100%;
                    min-height: ${config.minIframeHeight}px;
                }
                
                .content-renderer-iframe {
                    width: 100%;
                    border: none;
                    display: block;
                    transition: height 0.3s ease;
                }
                
                .content-renderer-iframe-wrapper.fullscreen {
                    position: fixed !important;
                    top: 0 !important;
                    left: 0 !important;
                    width: 100vw !important;
                    height: 100vh !important;
                    z-index: 99999 !important;
                    border-radius: 0 !important;
                    margin: 0 !important;
                }
                
                .content-renderer-iframe-wrapper.fullscreen .content-renderer-iframe-container {
                    height: calc(100vh - 44px) !important;
                    min-height: unset !important;
                }
                
                .content-renderer-iframe-wrapper.fullscreen .content-renderer-iframe {
                    height: 100% !important;
                }
                
                .renderer-score-notification {
                    position: fixed;
                    top: 80px;
                    right: 24px;
                    background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
                    color: white;
                    padding: 20px 28px;
                    border-radius: 16px;
                    box-shadow: 0 10px 40px rgba(17, 153, 142, 0.4);
                    z-index: 99998;
                    transform: translateX(120%);
                    transition: transform 0.4s cubic-bezier(0.68, -0.55, 0.265, 1.55);
                    max-width: 360px;
                }
                
                .renderer-score-notification.show {
                    transform: translateX(0);
                }
                
                .renderer-score-notification.hide {
                    transform: translateX(120%);
                }
                
                .notification-content {
                    display: flex;
                    align-items: center;
                    gap: 16px;
                }
                
                .notification-icon {
                    font-size: 42px;
                    animation: bounce 0.6s ease infinite alternate;
                }
                
                @keyframes bounce {
                    from { transform: translateY(0); }
                    to { transform: translateY(-8px); }
                }
                
                .notification-text {
                    flex: 1;
                }
                
                .notification-title {
                    font-size: 14px;
                    opacity: 0.95;
                    margin-bottom: 4px;
                }
                
                .notification-score {
                    font-size: 28px;
                    font-weight: 800;
                    letter-spacing: 1px;
                }
                
                .notification-details {
                    font-size: 13px;
                    opacity: 0.9;
                    margin-top: 6px;
                }
                
                .notification-close {
                    background: rgba(255,255,255,0.2);
                    border: none;
                    color: white;
                    width: 28px;
                    height: 28px;
                    border-radius: 50%;
                    cursor: pointer;
                    font-size: 16px;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    transition: background 0.2s;
                }
                
                .notification-close:hover {
                    background: rgba(255,255,255,0.3);
                }
                
                .renderer-alert-overlay {
                    position: fixed;
                    top: 0;
                    left: 0;
                    width: 100%;
                    height: 100%;
                    background: rgba(0, 0, 0, 0.5);
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    z-index: 99997;
                    animation: fadeIn 0.2s ease;
                }
                
                @keyframes fadeIn {
                    from { opacity: 0; }
                    to { opacity: 1; }
                }
                
                .renderer-alert-modal {
                    background: white;
                    padding: 32px;
                    border-radius: 16px;
                    box-shadow: 0 20px 60px rgba(0,0,0,0.3);
                    max-width: 480px;
                    width: 90%;
                    animation: scaleIn 0.3s cubic-bezier(0.68, -0.55, 0.265, 1.55);
                }
                
                @keyframes scaleIn {
                    from { transform: scale(0.9); opacity: 0; }
                    to { transform: scale(1); opacity: 1; }
                }
                
                .alert-content {
                    text-align: center;
                }
                
                .alert-icon {
                    font-size: 48px;
                    margin-bottom: 16px;
                }
                
                .alert-message {
                    font-size: 16px;
                    color: #334155;
                    margin-bottom: 24px;
                    line-height: 1.6;
                }
                
                .alert-close-btn {
                    padding: 12px 32px;
                    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                    color: white;
                    border: none;
                    border-radius: 8px;
                    cursor: pointer;
                    font-size: 15px;
                    font-weight: 600;
                    transition: transform 0.2s, box-shadow 0.2s;
                }
                
                .alert-close-btn:hover {
                    transform: translateY(-2px);
                    box-shadow: 0 5px 20px rgba(102, 126, 234, 0.4);
                }
                
                .renderer-alert-error .alert-close-btn {
                    background: linear-gradient(135deg, #dc3545 0%, #c82333 100%);
                }
                
                .renderer-alert-success .alert-close-btn {
                    background: linear-gradient(135deg, #28a745 0%, #218838 100%);
                }
            `;
            
            document.head.appendChild(css);
        },

        render: function(content, container, options) {
            if (!container) {
                console.error('ContentRenderer: 必须提供容器元素');
                return false;
            }

            if (!content || typeof content !== 'string') {
                container.innerHTML = '';
                return false;
            }

            this.init(options);

            ScrollPositionManager.save();

            var detection = detectContentType(content);
            console.log('📊 ContentRenderer 检测结果:', detection);

            switch (detection.type) {
                case 'interactive':
                case 'semi-interactive':
                    var iframeWrapper = createIframeWrapper(content, options);
                    container.innerHTML = '';
                    container.appendChild(iframeWrapper);
                    
                    requestAnimationFrame(function() {
                        ScrollPositionManager.restore(150);
                    });
                    break;
                    
                case 'markdown':
                    renderMarkdownContent(content, container);
                    ScrollPositionManager.restore(50);
                    break;
                    
                default:
                    renderStaticContent(content, container);
                    break;
            }

            container.setAttribute('data-content-type', detection.type);
            container.setAttribute('data-detection-confidence', detection.confidence);

            return true;
        },

        detectType: function(content) {
            return detectContentType(content);
        },

        refreshIframe: function(btn) {
            var wrapper = btn.closest('.content-renderer-iframe-wrapper');
            if (!wrapper) return;

            var iframe = wrapper.querySelector('.content-renderer-iframe');
            var iframeId = wrapper.dataset.iframeId;
            var iframeState = state.activeIframes.get(iframeId);

            if (iframe && iframeState) {
                iframe.srcdoc = enhanceInteractiveHTML(iframeState.originalContent);
            }
        },

        toggleFullscreen: function(btn) {
            var wrapper = btn.closest('.content-renderer-iframe-wrapper');
            if (!wrapper) return;

            wrapper.classList.toggle('fullscreen');
            btn.textContent = wrapper.classList.contains('fullscreen') ? '⛶' : '⛶';
            btn.title = wrapper.classList.contains('fullscreen') ? '退出全屏' : '全屏显示';

            if (wrapper.classList.contains('fullscreen')) {
                document.body.style.overflow = 'hidden';
            } else {
                document.body.style.overflow = '';
            }
        },

        openInNewTab: function(btn) {
            var wrapper = btn.closest('.content-renderer-iframe-wrapper');
            if (!wrapper) return;

            var iframeId = wrapper.dataset.iframeId;
            var iframeState = state.activeIframes.get(iframeId);

            if (iframeState) {
                var newWindow = window.open('', '_blank');
                if (newWindow) {
                    newWindow.document.write(enhanceInteractiveHTML(iframeState.originalContent));
                    newWindow.document.close();
                }
            }
        },

        destroy: function(container) {
            if (container) {
                var iframeWrapper = container.querySelector('.content-renderer-iframe-wrapper');
                if (iframeWrapper) {
                    var iframeId = iframeWrapper.dataset.iframeId;
                    
                    if (iframeId && state.activeIframes.has(iframeId)) {
                        var iframeData = state.activeIframes.get(iframeId);
                        
                        if (iframeData.wrapper.dataset.blobUrl) {
                            URL.revokeObjectURL(iframeData.wrapper.dataset.blobUrl);
                        }
                        
                        state.activeIframes.delete(iframeId);
                    }
                    
                    container.innerHTML = '';
                }
            }
        },

        getAllActiveIframes: function() {
            return Array.from(state.activeIframes.entries());
        },

        getConfig: function() {
            return JSON.parse(JSON.stringify(config));
        },

        updateConfig: function(newConfig) {
            config = Object.assign(config, newConfig || {});
            return this;
        }
    };
})();

if (typeof module !== 'undefined' && module.exports) {
    module.exports = ContentRenderer;
}
