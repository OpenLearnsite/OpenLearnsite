var kindEditorObj;
                    var wangEditorObj;
                    var vditorObj;
                    var currentEditor = 'kindeditor';
                    var lastVditorMarkdown = null;
                    var lastVditorHtml = '';
                     var vditorReady = false;
                     var pendingVditorHtml = null;
                     var lastActivityPlanDraftResponse = null;
                     var lastFullLessonDraftResponse = null;
                       var activityPlanSectionStates = {
                           teachingGoals: { isLoading: false, error: '' },
                           activitySteps: { isLoading: false, error: '' },
                           resources: { isLoading: false, error: '' },
                           assessment: { isLoading: false, error: '' },
                           teacherReminder: { isLoading: false, error: '' }
                       };
                       var activityPlanSelectionState = {
                           teachingGoals: false,
                           activitySteps: false,
                           resources: false,
                           assessment: false,
                          teacherReminder: false
                      };
                      var activityPlanDraftStatus = {
                          hasDraft: false,
                          updatedAt: ''
                      };
                      var fullLessonBlockStates = {};
                     var activityPlanSectionLabels = {
                           teachingGoals: '教学目标',
                           activitySteps: '活动步骤',
                           resources: '教学资源',
                           assessment: '评价设计',
                           teacherReminder: '教师提醒'
                       };
                       var courseEditFeedbackState = {
                           lastFocusedElement: null
                       };
                       var cid = window.__courseeditConfig.myCid;
                    var ty = "Course";
                    var upjs = '../kindeditor/aspnet/upload_json.aspx?cid=' + cid + '&ty=' + ty;
                    var fmjs = '../kindeditor/aspnet/file_manager_json.aspx?cid=' + cid + '&ty=' + ty;

                    var editorModal = new EditorUploadModal({
                        cid: cid,
                        ty: ty,
                        kindEditor: null,
                        wangEditor: null,
                        vditor: null,
                        getCurrentEditor: function() { return currentEditor; }
                    });

                    function openCourseEditKindEditorModal(mode) {
                        if (currentEditor !== 'kindeditor') {
                            showCourseEditFeedbackModal('请先切换到 KindEditor，再使用文件或 web 视频插入。', 'info');
                            return false;
                        }
                        editorModal.open(mode);
                        return false;
                    }

                    function initializeCourseEditKindEditorToolbarHooks(editor) {
                        if (!editor || editor.__courseEditKindEditorHooksBound) {
                            return;
                        }

                        editor.__courseEditKindEditorHooksBound = true;

                        // KindEditor 的 clickToolbar 处理器是「追加」语义：原生插件（如右键表格
                        // 属性）后续加载时会再注册同名处理器，导致一次点击同时打开原生对话框和
                        // 页面弹窗并残留遮罩。这里让页面弹窗独占这些按钮：先清空，再屏蔽后续同名注册。
                        var courseEditHookNames = ['image', 'flash', 'insertfile', 'flv', 'freemind', 'table'];
                        var courseEditOrigHandler = editor.handler;
                        editor.handler = function (name, fn) {
                            if (typeof fn === 'function'
                                && courseEditHookNames.indexOf(String(name).replace('clickToolbar', '')) > -1
                                && (editor._handlers[name] || []).length > 0) {
                                return editor;
                            }
                            return courseEditOrigHandler.apply(this, arguments);
                        };
                        courseEditHookNames.forEach(function (name) {
                            editor._handlers['clickToolbar' + name] = [];
                        });

                        // 插件是懒加载的：在插件脚本加载完成前重复点击同一按钮，会让插件被重复
                        // 执行、注册多个处理器，一次点击弹出多个对话框（如“超级链接”“scratch”）。
                        // 加载期间忽略重复点击，只保留首次点击的回调。
                        var courseEditPendingClick = {};
                        var courseEditOrigClickToolbar = editor.clickToolbar;
                        editor.clickToolbar = function (name, fn) {
                            if (typeof fn === 'function' || this._handlers['clickToolbar' + name]) {
                                return courseEditOrigClickToolbar.apply(this, arguments);
                            }
                            if (courseEditPendingClick[name]) {
                                return this;
                            }
                            courseEditPendingClick[name] = true;
                            var self = this;
                            this.loadPlugin(name, function () {
                                courseEditPendingClick[name] = false;
                                self.handler('clickToolbar' + name);
                            });
                            return this;
                        };

                        editor.clickToolbar('image', function () {
                            return openCourseEditKindEditorModal('image');
                        });
                        editor.clickToolbar('flash', function () {
                            return openCourseEditKindEditorModal('flash');
                        });
                        editor.clickToolbar('insertfile', function () {
                            return openCourseEditKindEditorModal('file');
                        });
                        editor.clickToolbar('flv', function () {
                            return openCourseEditKindEditorModal('video');
                        });
                        editor.clickToolbar('freemind', function () {
                            return openCourseEditKindEditorModal('freemind');
                        });
                        editor.clickToolbar('table', function () {
                            return openCourseEditKindEditorModal('table');
                        });
                    }

                    KindEditor.ready(function (K) {
                        kindEditorObj = K.create('textarea[name="ctl00$Content$mcontent"]', {
                            resizeType: 1,
                            newlineTag: "br",
                            cssPath: ['../kindeditor/plugins/code/prettify.css'],
                            uploadJson: upjs,
                            fileManagerJson: fmjs,
                            allowFileManager: true,
                            filterMode: false,
                            afterCreate: function () {
                                editorModal.config.kindEditor = this;
                                initializeCourseEditKindEditorToolbarHooks(this);
                                window.setTimeout(autoSelectInitialEditor, 0);
                            }});
                    });
                     function isProbablyHtml(content) {
                         return /<\/?[a-z][\s\S]*>/i.test(content || '');
                     }

                     function isLikelyMarkdown(content) {
                         if (!content) return false;
                         return /```/.test(content)
                             || /^#{1,6}\s/m.test(content)
                             || /^\s*[-*+]\s/m.test(content)
                             || /^\s*\d+\.\s/m.test(content)
                             || /\[[^\]]+\]\([^)]+\)/.test(content)
                             || /!\[[^\]]*\]\([^)]+\)/.test(content)
                             || /^\s*>\s/m.test(content)
                             || /\*\*[^*\n]+\*\*/.test(content)
                             || /^\s*\|.+\|\s*$/m.test(content)
                             || /^\s*(?:-{3,}|\*{3,}|_{3,})\s*$/m.test(content);
                     }

                     // 学案正文可能被 KindEditor 用 <p>/<br> 包裹后存回，先还原成纯文本再判定，
                     // 避免“用 Vditor 保存的 Markdown 再次编辑时被判断成非 Markdown”。
                     function looksLikeMarkdownContent(content) {
                         if (!content) return false;
                         if (isLikelyMarkdown(content)) return true;
                         var normalized = String(content)
                             .replace(/<style[\s\S]*?<\/style>/gi, ' ')
                             .replace(/<script[\s\S]*?<\/script>/gi, ' ')
                             .replace(/<br\s*\/?>/gi, '\n')
                             .replace(/<\/(?:p|div|li|h[1-6]|tr|blockquote|pre|section|article)>/gi, '\n')
                             .replace(/<[^>]*>/g, '');
                         return isLikelyMarkdown(normalized);
                     }

                     function normalizedEditorChoiceStorageKey() {
                         var cid = window.__courseeditConfig && window.__courseeditConfig.myCid;
                         return cid ? 'courseedit_editor_' + cid : '';
                     }

                     function readEditorChoice() {
                         var key = normalizedEditorChoiceStorageKey();
                         if (!key) return '';
                         try {
                             return window.localStorage.getItem(key) || '';
                         } catch (e) {
                             return '';
                         }
                     }

                     function rememberEditorChoice(type) {
                         var key = normalizedEditorChoiceStorageKey();
                         if (!key || !type) return;
                         try {
                             window.localStorage.setItem(key, type);
                         } catch (e) {}
                     }

                     function normalizeEditorContent(content) {
                         return (content || '').replace(/\s+/g, ' ').trim();
                     }

                     function getPreferredVditorValue(content) {
                         if (!content) return '';
                         return isProbablyHtml(content) ? safeHtml2Md(content) : content;
                     }

                     function rememberVditorState() {
                         if (!vditorObj) return;
                         lastVditorMarkdown = vditorObj.getValue();
                         lastVditorHtml = vditorObj.getHTML();
                     }

                     function shouldRestoreSavedMarkdown(currentHtml) {
                         if (lastVditorMarkdown === null) return false;
                         var currentNormalized = normalizeEditorContent(currentHtml);
                         var savedNormalized = normalizeEditorContent(lastVditorHtml);
                         return currentNormalized === '' || currentNormalized === savedNormalized;
                     }

                     function autoSelectInitialEditor() {
                         var selector = document.getElementById('editorSelector');
                         var field = document.getElementById(window.__courseeditConfig.mcontentId);
                         if (!selector || !field) return;
                         // 优先恢复该学案上次保存时使用的编辑器，避免只靠正文启发式判断。
                         var remembered = readEditorChoice();
                         if (remembered === 'kindeditor' || remembered === 'wangeditor' || remembered === 'vditor') {
                             selector.value = remembered;
                             switchEditor(remembered);
                             return;
                         }
                         if (looksLikeMarkdownContent(field.value)) {
                             selector.value = 'vditor';
                             switchEditor('vditor');
                         }
                     }

                     function getCourseEditFeedbackElements() {
                         return {
                             modal: document.getElementById('CourseEditFeedbackModal'),
                             status: document.getElementById('CourseEditFeedbackStatus'),
                             message: document.getElementById('CourseEditFeedbackMessage'),
                             close: document.getElementById('CourseEditFeedbackClose'),
                             confirm: document.getElementById('CourseEditFeedbackConfirm')
                         };
                     }

                     function setCourseEditCollapsiblePanelState(panel, isExpanded) {
                         if (!panel) {
                             return;
                         }

                         var toggle = panel.querySelector('.ai-panel-toggle');
                         var content = panel.querySelector('.ai-panel-collapsible');
                         panel.classList.toggle('is-collapsed', !isExpanded);
                         if (toggle) {
                             toggle.setAttribute('aria-expanded', isExpanded ? 'true' : 'false');
                         }
                         if (content) {
                             content.hidden = !isExpanded;
                         }
                     }

                     function toggleCourseEditPlanPanel(forceExpanded) {
                         var panel = document.getElementById('courseedit-plan-panel');
                         if (!panel) {
                             return;
                         }

                         var isExpanded = typeof forceExpanded === 'boolean'
                             ? forceExpanded
                             : panel.classList.contains('is-collapsed');
                         setCourseEditCollapsiblePanelState(panel, isExpanded);
                     }

                     function closeCourseEditFeedbackModal() {
                         var elements = getCourseEditFeedbackElements();
                         if (!elements.modal) {
                             return;
                         }

                         elements.modal.classList.remove('is-open');
                         elements.modal.setAttribute('aria-hidden', 'true');
                         if (courseEditFeedbackState.lastFocusedElement && typeof courseEditFeedbackState.lastFocusedElement.focus === 'function') {
                             courseEditFeedbackState.lastFocusedElement.focus();
                         }
                     }

                     function showCourseEditFeedbackModal(message, type) {
                         var elements = getCourseEditFeedbackElements();
                         var feedbackType = type === 'success' ? 'success' : (type === 'error' ? 'error' : 'info');
                         if (!elements.modal || !elements.message || !message) {
                             return;
                         }

                         courseEditFeedbackState.lastFocusedElement = document.activeElement;
                         if (elements.status) {
                             elements.status.className = 'course-edit-feedback-status is-' + feedbackType;
                             elements.status.textContent = feedbackType === 'success' ? '成功' : (feedbackType === 'error' ? '错误' : '提示');
                         }
                         elements.message.textContent = message;
                         elements.modal.classList.add('is-open');
                         elements.modal.setAttribute('aria-hidden', 'false');
                         if (elements.confirm) {
                             elements.confirm.focus();
                         }
                     }

                     function initializeCourseEditFeedbackModal() {
                         var elements = getCourseEditFeedbackElements();
                         if (!elements.modal || elements.modal.__courseEditFeedbackBound) {
                             return;
                         }

                         function closeHandler() {
                             closeCourseEditFeedbackModal();
                         }

                         if (elements.close) {
                             elements.close.addEventListener('click', closeHandler);
                         }
                         if (elements.confirm) {
                             elements.confirm.addEventListener('click', closeHandler);
                         }
                         elements.modal.addEventListener('click', function (event) {
                             if (event.target === elements.modal) {
                                 closeHandler();
                             }
                         });
                         document.addEventListener('keydown', function (event) {
                             if (event.key === 'Escape' && elements.modal.classList.contains('is-open')) {
                                 closeHandler();
                             }
                         });
                         elements.modal.__courseEditFeedbackBound = true;
                     }

                     function showCourseEditPageFeedbackFromServer() {
                         var config = window.__courseeditConfig || {};
                         if (!config.feedbackMessage) {
                             return;
                         }

                         showCourseEditFeedbackModal(config.feedbackMessage, config.feedbackType || 'info');
                     }

                     function initWangEditor() {
                         if (wangEditorObj) return;
                         const { createEditor, createToolbar } = window.wangEditor;
                         const field = document.getElementById(window.__courseeditConfig.mcontentId);
                         wangEditorObj = createEditor({
                             selector: '#wangeditor-text',
                             html: kindEditorObj ? kindEditorObj.html() : (field ? field.value : ''),
                             config: {
                                 placeholder: '请输入内容...',
                                 MENU_CONF: {
                                     uploadImage: {
                                         server: upjs,
                                         customInsert(res, insertFn) {
                                             if (res.error === 0) insertFn(res.url);
                                             else showCourseEditFeedbackModal(res.message || '图片上传失败', 'error');
                                         }
                                     },
                                     uploadAttachment: {
                                         server: upjs,
                                         customInsert(res) {
                                              if (res.error === 0) LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                              else showCourseEditFeedbackModal(res.message || '附件上传失败', 'error');
                                         }
                                     },
                                     uploadFile: {
                                         server: upjs,
                                         customInsert(res) {
                                              if (res.error === 0) LearnSiteEditorUploadHelper.insertUploadedLinkToWangEditor(wangEditorObj, res);
                                              else showCourseEditFeedbackModal(res.message || '文件上传失败', 'error');
                                         }
                                     }
                                 }
                             }
                         });
                         editorModal.config.wangEditor = wangEditorObj;
                        createToolbar({ editor: wangEditorObj, selector: '#wangeditor-toolbar', config: {} });
                     }

                     function safeHtml2Md(html) {
                         try {
                             if (vditorObj && vditorObj.vditor && vditorObj.vditor.lute) return vditorObj.vditor.lute.HTML2Md(html);
                             var l = Lute.New();
                             return l.HTML2Md(html);
                         } catch (e) {
                             return html;
                         }
                     }

                      function initVditor() {
                          if (vditorObj) return;
                          const field = document.getElementById(window.__courseeditConfig.mcontentId);
                          let initialContent = getPreferredVditorValue(lastVditorMarkdown !== null ? lastVditorMarkdown : (kindEditorObj ? kindEditorObj.html() : (field ? field.value : '')));
                          vditorObj = new Vditor('vditor-container', {
                             height: 400,
                                 width: '100%',
                             mode: 'sv',
                             upload: { handler: function (files) { LearnSiteEditorUploadHelper.handleVditorUpload(vditorObj, upjs, files); } },
                             preview: { mode: 'both' },
                             cache: { enable: false },
                              after: () => {
                                  vditorReady = true;
                                  editorModal.config.vditor = vditorObj;
                                  let contentToSet = pendingVditorHtml !== null ? pendingVditorHtml : initialContent;
                                  vditorObj.setValue(contentToSet || '');
                                  if (vditorObj.vditor && vditorObj.vditor.options && vditorObj.vditor.options.preview) {
                                      vditorObj.vditor.options.preview.mode = 'both';
                                  }
                                  rememberVditorState();
                                  pendingVditorHtml = null;
                              }
                          });
                      }

                     function switchEditor(type) {
                         currentEditor = type;
                         var kindContainer = document.querySelector('.ke-container');
                         var wangContainer = document.getElementById('wangeditor-wrap');
                         var vditorContainer = document.getElementById('vditor-wrap');
                         var currentHtml = '';
                         if (kindContainer && kindContainer.style.display !== 'none' && kindEditorObj) currentHtml = kindEditorObj.html();
                         else if (wangContainer && wangContainer.style.display !== 'none' && wangEditorObj) currentHtml = wangEditorObj.getHtml();
                         else if (vditorContainer && vditorContainer.style.display !== 'none' && vditorObj && vditorReady) {
                             rememberVditorState();
                             currentHtml = lastVditorHtml;
                         }
                         if (kindContainer) kindContainer.style.display = 'none';
                         if (wangContainer) wangContainer.style.display = 'none';
                         if (vditorContainer) vditorContainer.style.display = 'none';
                         if (type === 'kindeditor') {
                             if (kindContainer) kindContainer.style.display = 'block';
                             if (kindEditorObj && currentHtml) kindEditorObj.html(currentHtml);
                         } else if (type === 'wangeditor') {
                             if (wangContainer) wangContainer.style.display = 'block';
                             initWangEditor();
                             if (wangEditorObj && currentHtml) wangEditorObj.setHtml(currentHtml);
                          } else if (type === 'vditor') {
                              if (vditorContainer) vditorContainer.style.display = 'block';
                              var vditorContent = shouldRestoreSavedMarkdown(currentHtml) ? lastVditorMarkdown : getPreferredVditorValue(currentHtml);
                              if (!vditorObj) {
                                  pendingVditorHtml = vditorContent;
                                  initVditor();
                              } else if (vditorReady) {
                                  if (vditorObj.vditor && vditorObj.vditor.options && vditorObj.vditor.options.preview) {
                                      vditorObj.vditor.options.preview.mode = 'both';
                                  }
                                  vditorObj.setValue(vditorContent || '');
                                  rememberVditorState();
                              } else {
                                  pendingVditorHtml = vditorContent;
                              }
                         }
                     }

function syncContent() {
                          return syncEditorsBeforeSubmit();
                       }

                      function computeEditorSyncState(options) {
                          var htmlToMarkdown = options && options.htmlToMarkdown ? options.htmlToMarkdown : getPreferredVditorValue;
                          var currentMode = options && options.currentEditor ? options.currentEditor : 'kindeditor';
                          var fieldValue = options && typeof options.currentFieldValue === 'string' ? options.currentFieldValue : '';
                          var kindHtml = options && typeof options.kindHtml === 'string' ? options.kindHtml : '';
                          var wangHtml = options && typeof options.wangHtml === 'string' ? options.wangHtml : '';
                          var vditorMarkdown = options && typeof options.vditorMarkdown === 'string' ? options.vditorMarkdown : '';
                          var vditorHtml = options && typeof options.vditorHtml === 'string' ? options.vditorHtml : '';
                          var canonicalContent = fieldValue;

                          if (currentMode === 'kindeditor') {
                              canonicalContent = kindHtml;
                          } else if (currentMode === 'wangeditor') {
                              canonicalContent = wangHtml;
                          } else if (currentMode === 'vditor') {
                              canonicalContent = vditorMarkdown;
                          }

                          canonicalContent = canonicalContent || '';
                          return {
                              canonicalContent: canonicalContent,
                              fieldValue: canonicalContent,
                              kindEditorValue: canonicalContent,
                              wangEditorValue: currentMode === 'vditor' ? htmlToMarkdown(vditorHtml || canonicalContent) : canonicalContent,
                              vditorMarkdown: currentMode === 'vditor' ? canonicalContent : htmlToMarkdown(canonicalContent),
                              vditorHtml: currentMode === 'vditor' ? (vditorHtml || '') : ''
                          };
                      }

                      function applyEditorSyncState(syncState) {
                          var field = document.getElementById(window.__courseeditConfig.mcontentId);
                          if (!field || !syncState) {
                              return true;
                          }

                          field.value = syncState.fieldValue || '';
                          if (kindEditorObj) {
                              kindEditorObj.html(syncState.kindEditorValue || '');
                          }
                          if (wangEditorObj) {
                              wangEditorObj.setHtml(syncState.wangEditorValue || '');
                          }

                          lastVditorMarkdown = syncState.vditorMarkdown || '';
                          lastVditorHtml = syncState.vditorHtml || '';

                          if (vditorObj) {
                              if (vditorReady) {
                                  vditorObj.setValue(lastVditorMarkdown);
                                  if (!lastVditorHtml && lastVditorMarkdown) {
                                      lastVditorHtml = vditorObj.getHTML();
                                  }
                              } else {
                                  pendingVditorHtml = lastVditorMarkdown;
                              }
                          }

                          return true;
                      }

                      function collectEditorSyncState() {
                          var field = document.getElementById(window.__courseeditConfig.mcontentId);
                          if (!field) {
                              return null;
                          }

                          var currentFieldValue = field.value || '';
                          var kindHtml = kindEditorObj ? kindEditorObj.html() : currentFieldValue;
                          var wangHtml = wangEditorObj ? wangEditorObj.getHtml() : currentFieldValue;
                          var vditorMarkdown = lastVditorMarkdown || '';
                          var vditorHtml = lastVditorHtml || '';

                          if (currentEditor === 'vditor' && vditorObj) {
                              rememberVditorState();
                              vditorMarkdown = lastVditorMarkdown || '';
                              vditorHtml = lastVditorHtml || '';
                          }

                          return computeEditorSyncState({
                              currentEditor: currentEditor,
                              currentFieldValue: currentFieldValue,
                              kindHtml: kindHtml,
                              wangHtml: wangHtml,
                              vditorMarkdown: vditorMarkdown,
                              vditorHtml: vditorHtml,
                              htmlToMarkdown: getPreferredVditorValue
                          });
                      }

                      function syncEditorsBeforeSubmit() {
                          var syncState = collectEditorSyncState();
                          if (!syncState) {
                              return true;
                          }

                          rememberEditorChoice(currentEditor);
                          return applyEditorSyncState(syncState);
                      }

                      function wireUnifiedSubmitSync() {
                          var form = document.forms && document.forms.length ? document.forms[0] : null;
                          if (form && !form.__courseeditSyncBound) {
                              form.addEventListener('submit', function () {
                                  syncEditorsBeforeSubmit();
                              }, true);
                              form.__courseeditSyncBound = true;
                          }

                          if (typeof window.__doPostBack === 'function' && !window.__courseeditOriginalDoPostBack) {
                              window.__courseeditOriginalDoPostBack = window.__doPostBack;
                              window.__doPostBack = function (eventTarget, eventArgument) {
                                  syncEditorsBeforeSubmit();
                                  return window.__courseeditOriginalDoPostBack(eventTarget, eventArgument);
                              };
                          }
                      }

                      function getActivityPlanElements() {
                         return {
                             topic: document.getElementById('activity-plan-topic'),
                             grade: document.getElementById('activity-plan-grade'),
                             duration: document.getElementById('activity-plan-duration'),
                             goals: document.getElementById('activity-plan-goals'),
                             fields: document.getElementById('activity-plan-fields'),
                             toggle: document.getElementById('activity-plan-toggle'),
                             button: document.getElementById('activity-plan-generate-btn'),
                             buttonText: document.getElementById('activity-plan-btn-text'),
                             loading: document.getElementById('activity-plan-loading'),
                             result: document.getElementById('activity-plan-result'),
                             draftBanner: document.getElementById('activity-plan-draft-banner'),
                             draftBannerText: document.getElementById('activity-plan-draft-banner-text')
                         };
                      }

                       function clearActivityPlanResult() {
                           var elements = getActivityPlanElements();
                           if (!elements.result) {
                               return;
                           }

                           elements.result.textContent = '';
                           lastActivityPlanDraftResponse = null;
                           lastFullLessonDraftResponse = null;
                           resetActivityPlanSectionStates();
                       }

                     function renderActivityPlanPlaceholder(message) {
                         var elements = getActivityPlanElements();
                         if (!elements.result) {
                             return;
                         }

                         elements.result.textContent = message || '';
                     }

                      function appendTextElement(parent, tagName, className, text) {
                         var element = document.createElement(tagName);
                         if (className) {
                             element.className = className;
                         }
                         element.textContent = text || '';
                         parent.appendChild(element);
                          return element;
                      }

                      function getActivityPlanSectionState(sectionKey) {
                          return activityPlanSectionStates[sectionKey] || { isLoading: false, error: '' };
                      }

                      function resetActivityPlanSectionStates() {
                           var keys = Object.keys(activityPlanSectionStates);
                           for (var i = 0; i < keys.length; i++) {
                               activityPlanSectionStates[keys[i]] = { isLoading: false, error: '' };
                           }
                       }

                       function resetActivityPlanSelections() {
                           var keys = Object.keys(activityPlanSelectionState);
                           for (var i = 0; i < keys.length; i++) {
                               activityPlanSelectionState[keys[i]] = false;
                           }
                       }


                      function getSelectedActivityPlanSections() {
                          var keys = Object.keys(activityPlanSelectionState);
                          var selected = [];
                          for (var i = 0; i < keys.length; i++) {
                              if (activityPlanSelectionState[keys[i]]) {
                                  selected.push(keys[i]);
                              }
                          }

                          return selected;
                      }

                      function toggleActivityPlanSectionSelection(sectionKey, isSelected) {
                          if (!Object.prototype.hasOwnProperty.call(activityPlanSelectionState, sectionKey)) {
                              return;
                          }

                          activityPlanSelectionState[sectionKey] = !!isSelected;
                      }

                      function getActivityPlanSectionLabel(sectionKey) {
                          return activityPlanSectionLabels[sectionKey] || sectionKey;
                      }

                      function escapeActivityPlanHtml(text) {
                          return (text || '')
                              .replace(/&/g, '&amp;')
                              .replace(/</g, '&lt;')
                              .replace(/>/g, '&gt;')
                              .replace(/"/g, '&quot;')
                              .replace(/'/g, '&#39;');
                      }

                      function resetFullLessonBlockStates(blocks) {
                          fullLessonBlockStates = {};
                          if (!blocks || !blocks.length) {
                              return;
                          }

                          for (var i = 0; i < blocks.length; i++) {
                              var block = blocks[i] || {};
                              var blockKey = (block.blockKey || '').trim();
                              if (!blockKey) {
                                  continue;
                              }

                              fullLessonBlockStates[blockKey] = { isLoading: false, error: '' };
                          }
                      }

                      function getFullLessonBlockState(blockKey) {
                          return fullLessonBlockStates[blockKey] || { isLoading: false, error: '' };
                      }

                      function setFullLessonBlockState(blockKey, isLoading, error) {
                          if (!blockKey) {
                              return;
                          }

                          fullLessonBlockStates[blockKey] = {
                              isLoading: !!isLoading,
                              error: error || ''
                          };
                      }

                      function setActivityPlanDraftStatus(hasDraft, updatedAt) {
                          activityPlanDraftStatus = {
                              hasDraft: !!hasDraft,
                              updatedAt: updatedAt || ''
                          };
                          renderActivityPlanDraftBanner();
                      }

                       function renderActivityPlanDraftBanner() {
                           var elements = getActivityPlanElements();
                           if (!elements.draftBanner || !elements.draftBannerText) {
                               return;
                           }

                          if (!activityPlanDraftStatus.hasDraft) {
                              elements.draftBanner.style.display = 'none';
                              return;
                          }

                           var bannerText = '当前课程存在已保存的活动计划草案，可选择继续编辑。';
                           if (activityPlanDraftStatus.updatedAt) {
                               bannerText = '当前课程存在已保存的整课活动计划草案，最近更新于 ' + activityPlanDraftStatus.updatedAt + '。';
                           }

                           elements.draftBannerText.textContent = bannerText;
                           elements.draftBanner.style.display = 'block';
                       }

                      function setActivityPlanSectionState(sectionKey, isLoading, error) {
                          if (!activityPlanSectionStates[sectionKey]) {
                              return;
                          }

                          activityPlanSectionStates[sectionKey] = {
                              isLoading: !!isLoading,
                              error: error || ''
                          };
                      }

                      function appendActivityPlanSectionHeader(card, title, sectionKey) {
                           var state = getActivityPlanSectionState(sectionKey);
                           var head = document.createElement('div');
                           head.className = 'activity-plan-card-head';
                           appendTextElement(head, 'h4', 'activity-plan-card-title', title);

                           var actions = document.createElement('div');
                           actions.className = 'activity-plan-card-actions';

                           var selectLabel = document.createElement('label');
                           selectLabel.className = 'activity-plan-section-select';
                           var checkbox = document.createElement('input');
                           checkbox.type = 'checkbox';
                           checkbox.checked = !!activityPlanSelectionState[sectionKey];
                           checkbox.onchange = function () {
                               toggleActivityPlanSectionSelection(sectionKey, checkbox.checked);
                           };
                           selectLabel.appendChild(checkbox);
                           selectLabel.appendChild(document.createTextNode('选择'));
                           actions.appendChild(selectLabel);

                           var button = document.createElement('button');
                           button.type = 'button';
                           button.className = 'activity-plan-section-action';
                           button.textContent = '应用本节';
                           button.disabled = false;
                           button.onclick = function () {
                               applySelectedActivityPlanSections([sectionKey]);
                           };
                           actions.appendChild(button);

                           button = document.createElement('button');
                           button.type = 'button';
                           button.className = 'activity-plan-section-action';
                           button.textContent = state.isLoading ? '正在重生成...' : '重生成本节';
                           button.disabled = state.isLoading;
                           button.onclick = function () {
                               regenerateActivityPlanSection(sectionKey);
                           };
                           actions.appendChild(button);
                           head.appendChild(actions);
                           card.appendChild(head);
                       }

                      function appendActivityPlanSectionStatus(card, sectionKey) {
                          var state = getActivityPlanSectionState(sectionKey);
                          if (state.isLoading) {
                              appendTextElement(card, 'div', 'activity-plan-section-status is-loading', '正在重生成当前章节，其余预览内容保持不变。');
                          } else if (state.error) {
                              appendTextElement(card, 'div', 'activity-plan-section-status is-error', state.error);
                          }
                      }

                      function renderActivityPlanListCard(container, title, items, sectionKey) {
                          if (!items || !items.length) {
                              return;
                          }

                          var card = document.createElement('section');
                          card.className = 'activity-plan-card';
                          appendActivityPlanSectionHeader(card, title, sectionKey);
                          var list = document.createElement('ul');
                          list.className = 'activity-plan-list';
                          for (var i = 0; i < items.length; i++) {
                              appendTextElement(list, 'li', '', items[i]);
                          }
                          card.appendChild(list);
                          appendActivityPlanSectionStatus(card, sectionKey);
                          container.appendChild(card);
                      }

                      function renderActivityPlanStepsCard(container, steps, sectionKey) {
                          if (!steps || !steps.length) {
                              return;
                          }

                          var card = document.createElement('section');
                          card.className = 'activity-plan-card';
                          appendActivityPlanSectionHeader(card, '活动步骤', sectionKey);

                          for (var i = 0; i < steps.length; i++) {
                              var step = steps[i] || {};
                             var stepWrap = document.createElement('div');
                             stepWrap.className = 'activity-plan-step';

                             var head = document.createElement('div');
                             head.className = 'activity-plan-step-head';
                             appendTextElement(head, 'div', 'activity-plan-step-title', (i + 1) + '. ' + (step.title || '未命名步骤'));
                             appendTextElement(head, 'div', 'activity-plan-step-minutes', step.minutes || '');
                             stepWrap.appendChild(head);

                             var grid = document.createElement('div');
                             grid.className = 'activity-plan-step-grid';
                             appendActivityPlanField(grid, '教师活动', step.teacherAction);
                             appendActivityPlanField(grid, '学生活动', step.studentAction);
                             appendActivityPlanField(grid, '互动方式', step.interactionMethod);
                             appendActivityPlanField(grid, '资源建议', step.resourceSuggestion);
                             appendActivityPlanField(grid, '评价检查', step.assessmentCheck);
                             stepWrap.appendChild(grid);

                             card.appendChild(stepWrap);
                          }

                          appendActivityPlanSectionStatus(card, sectionKey);
                          container.appendChild(card);
                      }

                      function appendActivityPlanField(container, label, value) {
                          var field = document.createElement('div');
                          appendTextElement(field, 'span', 'activity-plan-field-label', label);
                          appendTextElement(field, 'div', 'activity-plan-field-value', value || '');
                          container.appendChild(field);
                      }

                      function isFullLessonDraftResponse(responseData) {
                          return !!(responseData
                              && responseData.draft
                              && responseData.draft.blocks
                              && responseData.draft.blocks.length);
                      }

                       function getFullLessonBlockMeta(label, value) {
                           var item = document.createElement('span');
                           item.className = 'activity-plan-block-meta';
                           appendTextElement(item, 'strong', '', label + '：');
                           item.appendChild(document.createTextNode(value || '未提供'));
                           return item;
                       }

                       function getFullLessonBlockTypeBadge(blockType) {
                           var badge = document.createElement('span');
                           badge.className = 'activity-plan-block-type-badge';
                           badge.textContent = getBlockTypeDisplayName(blockType);
                           return badge;
                       }

                       function getBlockTypeDisplayName(blockType) {
                           var normalized = String(blockType || '').toLowerCase();
                           if (normalized === 'quiz') {
                               return '测验活动';
                           }

                           if (normalized === 'resource-study') {
                               return '资源学习';
                           }

                            if (normalized === 'webcourseware') {
                                return '网页课件';
                            }

                            if (normalized === 'guidedinquiry') {
                                return '引导探究';
                            }

                            if (normalized === 'mission') {
                                return '任务活动';
                           }

                           return blockType || 'unknown';
                       }

                       function getFullLessonBlockCardClass(blockType) {
                           var normalized = String(blockType || '').toLowerCase();
                           if (normalized === 'quiz') {
                               return 'activity-plan-card activity-plan-block-card is-quiz';
                           }

                           if (normalized === 'resource-study') {
                               return 'activity-plan-card activity-plan-block-card is-resource-study';
                           }

                            if (normalized === 'webcourseware') {
                                return 'activity-plan-card activity-plan-block-card is-web-courseware';
                            }

                            if (normalized === 'guidedinquiry') {
                                return 'activity-plan-card activity-plan-block-card is-guided-inquiry';
                            }

                            return 'activity-plan-card activity-plan-block-card';
                        }

                       function buildActivityPlanPreviewItems(block) {
                           var normalizedType = String(block && block.blockType || '').toLowerCase();
                           if (normalizedType === 'quiz') {
                               return buildQuizPreviewItems(block.quiz || null);
                           }

                           if (normalizedType === 'resource-study') {
                               return buildResourceStudyPreviewItems(block.resourceStudy || null);
                           }

                            if (normalizedType === 'webcourseware') {
                                return buildWebCoursewarePreviewItems(block.webCourseware || null);
                            }

                            if (normalizedType === 'guidedinquiry') {
                                return buildGuidedInquiryPreviewItems(block.guidedInquiry || null);
                            }

                            return [];
                        }

                       function buildQuizPreviewItems(quizPayload) {
                           if (!quizPayload) {
                               return [];
                           }

                           return [
                               { label: '试卷名称', value: quizPayload.examName || '' },
                               { label: '试题标题', value: quizPayload.paperTitle || '' },
                               { label: '题目摘要', value: quizPayload.questionSummary || '' },
                               { label: '考试时长', value: formatMinutesValue(quizPayload.duration) },
                               { label: '学案类型编码', value: quizPayload.ltype ? String(quizPayload.ltype) : '' }
                           ];
                       }

                       function buildResourceStudyPreviewItems(resourceStudyPayload) {
                           if (!resourceStudyPayload) {
                               return [];
                           }

                           return [
                               { label: '资源标题', value: resourceStudyPayload.mtitle || '' },
                               { label: '阅读内容摘要', value: summarizeHtmlText(resourceStudyPayload.mcontent || '') },
                               { label: '上传模式', value: resourceStudyPayload.mupload ? '需上传作品' : '阅读学习' },
                               { label: '学案类型编码', value: resourceStudyPayload.ltype ? String(resourceStudyPayload.ltype) : '' }
                           ];
                       }

                         function buildWebCoursewarePreviewItems(webCoursewarePayload) {
                            if (!webCoursewarePayload) {
                                return [];
                            }

                             return [
                                 { label: '课件标题', value: webCoursewarePayload.mtitle || '' },
                                { label: '课件摘要', value: webCoursewarePayload.lessonSummary || '' },
                                { label: '学习目标数', value: webCoursewarePayload.teachingGoals && webCoursewarePayload.teachingGoals.length ? String(webCoursewarePayload.teachingGoals.length) : '' },
                                { label: '讲解卡片数', value: webCoursewarePayload.explanationCards && webCoursewarePayload.explanationCards.length ? String(webCoursewarePayload.explanationCards.length) : '' },
                                { label: '互动练习数', value: webCoursewarePayload.practiceItems && webCoursewarePayload.practiceItems.length ? String(webCoursewarePayload.practiceItems.length) : '' },
                                { label: '首页地址', value: webCoursewarePayload.mback || '' },
                                { label: '资源文件类型', value: webCoursewarePayload.mfiletype || '' },
                                { label: '资源分类编码', value: webCoursewarePayload.mcategory ? String(webCoursewarePayload.mcategory) : '' },
                                 { label: '学案类型编码', value: webCoursewarePayload.ltype ? String(webCoursewarePayload.ltype) : '' }
                             ];
                        }

                        function buildGuidedInquiryPreviewItems(guidedInquiryPayload) {
                            if (!guidedInquiryPayload) {
                                return [];
                            }

                            return [
                                { label: '探究目标', value: guidedInquiryPayload.inquiryGoal || '' },
                                { label: '探究问题', value: guidedInquiryPayload.inquiryPrompt || '' },
                                { label: '回退原因', value: guidedInquiryPayload.fallbackReason || '' },
                                { label: '成果预期', value: guidedInquiryPayload.submissionExpectation || '' },
                                { label: '步骤数量', value: guidedInquiryPayload.steps && guidedInquiryPayload.steps.length ? String(guidedInquiryPayload.steps.length) : '' }
                            ];
                        }

                       function formatMinutesValue(value) {
                           if (value === null || value === undefined || value === '') {
                               return '';
                           }

                           return String(value).indexOf('分钟') >= 0 ? String(value) : String(value) + '分钟';
                       }

                       function summarizeHtmlText(text) {
                           var plainText = String(text || '')
                               .replace(/<[^>]+>/g, ' ')
                               .replace(/\s+/g, ' ')
                               .trim();
                           if (!plainText) {
                               return '';
                           }

                           if (plainText.length <= 90) {
                               return plainText;
                           }

                           return plainText.slice(0, 90) + '...';
                       }

                        function appendActivityPlanTypePreview(blockCard, block) {
                            var previewItems = buildActivityPlanPreviewItems(block);
                            if (!previewItems.length) {
                                return;
                            }

                           var previewWrap = document.createElement('section');
                           previewWrap.className = 'activity-plan-type-preview';
                           appendTextElement(previewWrap, 'h5', 'activity-plan-type-preview-title', '已有活动摘要');

                           var previewList = document.createElement('div');
                           previewList.className = 'activity-plan-type-preview-list';
                           for (var i = 0; i < previewItems.length; i++) {
                               var item = previewItems[i] || {};
                               if (!item.value) {
                                   continue;
                               }

                               var previewItem = document.createElement('div');
                               previewItem.className = 'activity-plan-type-preview-item';
                               appendTextElement(previewItem, 'span', 'activity-plan-type-preview-label', item.label);
                               appendTextElement(previewItem, 'div', 'activity-plan-type-preview-value', item.value);
                               previewList.appendChild(previewItem);
                           }

                           if (!previewList.childNodes.length) {
                               return;
                           }

                            previewWrap.appendChild(previewList);
                            blockCard.appendChild(previewWrap);
                        }

                        function appendGuidedInquirySummary(blockCard, block) {
                            var guidedInquiry = block && block.guidedInquiry;
                            if (!guidedInquiry) {
                                return;
                            }

                            var summary = document.createElement('section');
                            summary.className = 'activity-plan-inquiry-summary';
                            appendTextElement(summary, 'h5', 'activity-plan-inquiry-summary-title', '为何使用引导探究回退');

                            var summaryParts = [];
                            if (guidedInquiry.fallbackReason) {
                                summaryParts.push('原因：' + guidedInquiry.fallbackReason);
                            }
                            if (guidedInquiry.inquiryGoal) {
                                summaryParts.push('学生将围绕“' + guidedInquiry.inquiryGoal + '”开展探究。');
                            }
                            if (guidedInquiry.submissionExpectation) {
                                summaryParts.push('预期成果：' + guidedInquiry.submissionExpectation);
                            }

                            appendTextElement(summary, 'p', 'activity-plan-inquiry-summary-text', summaryParts.join(' '));
                            blockCard.appendChild(summary);
                        }

                      function appendFullLessonBlockStatus(card, blockKey) {
                          var state = getFullLessonBlockState(blockKey);
                          if (state.isLoading) {
                              appendTextElement(card, 'div', 'activity-plan-section-status is-loading', '正在重生成当前环节，其余整课草案保持不变。');
                          } else if (state.error) {
                              appendTextElement(card, 'div', 'activity-plan-section-status is-error', state.error);
                          }
                      }

                      function removeFullLessonBlock(blockKey) {
                          if (!lastFullLessonDraftResponse || !lastFullLessonDraftResponse.draft || !blockKey) {
                              return;
                          }

                          var currentDraft = lastFullLessonDraftResponse.draft;
                          var currentBlocks = currentDraft.blocks || [];
                          if (currentBlocks.length <= 1) {
                               showCourseEditFeedbackModal('整课草案至少需要保留一个环节，不能全部删除。', 'info');
                              return;
                          }

                          var nextBlocks = [];
                          for (var i = 0; i < currentBlocks.length; i++) {
                              var block = currentBlocks[i] || {};
                              if (!stringEqualsIgnoreCase(block.blockKey, blockKey)) {
                                  nextBlocks.push(block);
                              }
                          }

                          if (nextBlocks.length === currentBlocks.length) {
                              return;
                          }

                          for (var j = 0; j < nextBlocks.length; j++) {
                              nextBlocks[j].sort = j + 1;
                          }

                          lastFullLessonDraftResponse = {
                              providerDisplayName: lastFullLessonDraftResponse.providerDisplayName,
                              skillName: lastFullLessonDraftResponse.skillName,
                              draft: {
                                  schemaVersion: currentDraft.schemaVersion || 'v1.2-full-lesson',
                                  topic: currentDraft.topic || '',
                                  lessonSummary: currentDraft.lessonSummary || '',
                                  totalMinutes: currentDraft.totalMinutes || '',
                                  blocks: nextBlocks
                              }
                          };
                          renderActivityPlanDraft(lastFullLessonDraftResponse);
                      }

                      function stringEqualsIgnoreCase(left, right) {
                          return String(left || '').toLowerCase() === String(right || '').toLowerCase();
                      }

                      function renderFullLessonDraft(responseData) {
                          var elements = getActivityPlanElements();
                          if (!elements.result || !responseData || !responseData.draft) {
                              return;
                          }

                          var draft = responseData.draft;
                          var blocks = draft.blocks || [];
                          lastFullLessonDraftResponse = responseData;
                          lastActivityPlanDraftResponse = null;
                          elements.result.textContent = '';
                          resetActivityPlanSelections();

                          if (!Object.keys(fullLessonBlockStates).length || Object.keys(fullLessonBlockStates).length !== blocks.length) {
                              resetFullLessonBlockStates(blocks);
                          }

                          var container = document.createElement('div');
                          container.className = 'activity-plan-draft';

                          var meta = document.createElement('div');
                          meta.className = 'activity-plan-draft-meta';
                          meta.textContent = '当前为整课预览草案，不会自动写入学案内容。Provider：' + (responseData.providerDisplayName || '未标注') + '；技能：' + (responseData.skillName || '默认技能');
                          container.appendChild(meta);

                          var summaryCard = document.createElement('section');
                          summaryCard.className = 'activity-plan-card';
                          appendTextElement(summaryCard, 'h4', 'activity-plan-card-title', draft.topic || '整课草案');
                          appendTextElement(summaryCard, 'div', 'activity-plan-field-value', draft.lessonSummary || '当前整课草案已按顺序生成课堂环节，可逐块查看与调整。');
                          appendActivityPlanField(summaryCard, '总时长', draft.totalMinutes || '未提供');
                          container.appendChild(summaryCard);

                          if (!blocks.length) {
                              appendTextElement(container, 'div', 'activity-plan-block-empty', '当前整课草案还没有可展示的课堂环节。');
                              elements.result.appendChild(container);
                              return;
                          }

                          var blockList = document.createElement('div');
                          blockList.className = 'activity-plan-block-list';

                           for (var i = 0; i < blocks.length; i++) {
                               var block = blocks[i] || {};
                               var blockKey = block.blockKey || '';
                               var blockCard = document.createElement('section');
                               blockCard.className = getFullLessonBlockCardClass(block.blockType);

                               var head = document.createElement('div');
                               head.className = 'activity-plan-block-head';

                              var titleWrap = document.createElement('div');
                              titleWrap.className = 'activity-plan-block-title-wrap';
                              appendTextElement(titleWrap, 'span', 'activity-plan-block-order', String(block.sort || (i + 1)));

                               var titleContent = document.createElement('div');
                               appendTextElement(titleContent, 'h4', 'activity-plan-card-title', block.title || '未命名环节');
                               titleContent.appendChild(getFullLessonBlockTypeBadge(block.blockType));
                               titleWrap.appendChild(titleContent);
                               head.appendChild(titleWrap);

                              var actions = document.createElement('div');
                              actions.className = 'activity-plan-card-actions';

                              var removeButton = document.createElement('button');
                              removeButton.type = 'button';
                              removeButton.className = 'activity-plan-section-action';
                              removeButton.textContent = '移除此环节';
                              removeButton.disabled = getFullLessonBlockState(blockKey).isLoading;
                              removeButton.onclick = (function (key) {
                                  return function () {
                                      removeFullLessonBlock(key);
                                  };
                              })(blockKey);
                              actions.appendChild(removeButton);

                              var regenerateButton = document.createElement('button');
                              regenerateButton.type = 'button';
                              regenerateButton.className = 'activity-plan-section-action';
                              regenerateButton.textContent = getFullLessonBlockState(blockKey).isLoading ? '正在重生成...' : '重生成此环节';
                              regenerateButton.disabled = getFullLessonBlockState(blockKey).isLoading;
                              regenerateButton.onclick = (function (key) {
                                  return function () {
                                      regenerateFullLessonBlock(key);
                                  };
                              })(blockKey);
                              actions.appendChild(regenerateButton);

                              head.appendChild(actions);
                              blockCard.appendChild(head);

                               var metaList = document.createElement('div');
                               metaList.className = 'activity-plan-block-meta-list';
                               metaList.appendChild(getFullLessonBlockMeta('活动类型', getBlockTypeDisplayName(block.blockType)));
                               metaList.appendChild(getFullLessonBlockMeta('教学目的', block.teachingPurpose || '未提供'));
                               metaList.appendChild(getFullLessonBlockMeta('课堂位置', block.lessonPosition || '未提供'));
                               metaList.appendChild(getFullLessonBlockMeta('预计时长', block.minutes || '未提供'));
                               blockCard.appendChild(metaList);

                              appendTextElement(blockCard, 'div', 'activity-plan-block-summary', block.teacherAction || block.studentAction || '当前环节暂无详细动作描述。');

                              var grid = document.createElement('div');
                              grid.className = 'activity-plan-block-grid';
                              appendActivityPlanField(grid, '教师活动', block.teacherAction || '');
                              appendActivityPlanField(grid, '学生活动', block.studentAction || '');
                                appendActivityPlanField(grid, '学习材料', (block.materials || []).join('、'));
                                appendActivityPlanField(grid, '评价关注点', block.assessmentFocus || '');
                                appendActivityPlanField(grid, '草案状态', block.status || 'draft');
                                blockCard.appendChild(grid);

                                appendGuidedInquirySummary(blockCard, block);
                                appendActivityPlanTypePreview(blockCard, block);

                               appendFullLessonBlockStatus(blockCard, blockKey);
                               blockList.appendChild(blockCard);
                          }

                          container.appendChild(blockList);
                          elements.result.appendChild(container);
                      }

                       function renderActivityPlanDraft(responseData) {
                            var elements = getActivityPlanElements();
                            if (!elements.result || !responseData || !responseData.draft) {
                                return;
                            }

                           if (isFullLessonDraftResponse(responseData)) {
                               renderFullLessonDraft(responseData);
                               return;
                           }

                           var draft = responseData.draft;
                           lastActivityPlanDraftResponse = responseData;
                           lastFullLessonDraftResponse = null;
                           elements.result.textContent = '';
                           resetActivityPlanSelections();

                          var container = document.createElement('div');
                          container.className = 'activity-plan-draft';

                          var meta = document.createElement('div');
                          meta.className = 'activity-plan-draft-meta';
                          meta.textContent = '当前为预览草案，不会自动写入学案内容。Provider：' + (responseData.providerDisplayName || '未标注') + '；技能：' + (responseData.skillName || '默认技能');
                          container.appendChild(meta);

                          renderActivityPlanListCard(container, '教学目标', draft.teachingGoals || [], 'teachingGoals');
                          renderActivityPlanStepsCard(container, draft.activitySteps || [], 'activitySteps');
                          renderActivityPlanListCard(container, '教学资源', draft.resources || [], 'resources');
                          renderActivityPlanListCard(container, '评价设计', draft.assessment || [], 'assessment');

                          var reminderCard = document.createElement('section');
                          reminderCard.className = 'activity-plan-card';
                          appendActivityPlanSectionHeader(reminderCard, '教师提醒', 'teacherReminder');
                          appendTextElement(reminderCard, 'div', 'activity-plan-field-value', draft.teacherReminder || '');
                          appendActivityPlanSectionStatus(reminderCard, 'teacherReminder');
                          container.appendChild(reminderCard);

                          elements.result.appendChild(container);
                       }

                      function buildActivityPlanApplyBlocks(sectionKeys) {
                          if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                              return '';
                          }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft || !sectionKeys || !sectionKeys.length) {
                              return '';
                          }

                          var draft = lastActivityPlanDraftResponse.draft;
                          var blocks = [];
                          for (var i = 0; i < sectionKeys.length; i++) {
                              var sectionKey = sectionKeys[i];
                              var title = getActivityPlanSectionLabel(sectionKey);
                              if (sectionKey === 'teachingGoals') {
                                  blocks.push('<p><strong>【活动计划-' + title + '】</strong></p><ul><li>' + (draft.teachingGoals || []).map(escapeActivityPlanHtml).join('</li><li>') + '</li></ul>');
                              } else if (sectionKey === 'activitySteps') {
                                  var steps = draft.activitySteps || [];
                                  var stepHtml = [];
                                  for (var j = 0; j < steps.length; j++) {
                                      var step = steps[j] || {};
                                      stepHtml.push('<li><strong>' + escapeActivityPlanHtml((j + 1) + '. ' + (step.title || '')) + '</strong><br />时长：' + escapeActivityPlanHtml(step.minutes || '') + '<br />教师活动：' + escapeActivityPlanHtml(step.teacherAction || '') + '<br />学生活动：' + escapeActivityPlanHtml(step.studentAction || '') + '<br />互动方式：' + escapeActivityPlanHtml(step.interactionMethod || '') + '<br />资源建议：' + escapeActivityPlanHtml(step.resourceSuggestion || '') + '<br />评价检查：' + escapeActivityPlanHtml(step.assessmentCheck || '') + '</li>');
                                  }
                                  blocks.push('<p><strong>【活动计划-' + title + '】</strong></p><ol>' + stepHtml.join('') + '</ol>');
                              } else if (sectionKey === 'resources') {
                                  blocks.push('<p><strong>【活动计划-' + title + '】</strong></p><ul><li>' + (draft.resources || []).map(escapeActivityPlanHtml).join('</li><li>') + '</li></ul>');
                              } else if (sectionKey === 'assessment') {
                                  blocks.push('<p><strong>【活动计划-' + title + '】</strong></p><ul><li>' + (draft.assessment || []).map(escapeActivityPlanHtml).join('</li><li>') + '</li></ul>');
                              } else if (sectionKey === 'teacherReminder') {
                                  blocks.push('<p><strong>【活动计划-' + title + '】</strong></p><p>' + escapeActivityPlanHtml(draft.teacherReminder || '') + '</p>');
                              }
                          }

                          return blocks.join('');
                      }

                      function confirmActivityPlanApply(sectionKeys) {
                          if (!sectionKeys || !sectionKeys.length) {
                               showCourseEditFeedbackModal('请先选择要应用的章节', 'info');
                              return false;
                          }

                          var sectionNames = [];
                          for (var i = 0; i < sectionKeys.length; i++) {
                              sectionNames.push(getActivityPlanSectionLabel(sectionKeys[i]));
                          }

                          return window.confirm('将把以下章节追加到当前学案内容：' + sectionNames.join('、') + '。确认继续吗？');
                      }

                      function setCourseEditContentValue(content) {
                          var field = document.getElementById(window.__courseeditConfig.mcontentId);
                          if (!field) {
                              return;
                          }

                          field.value = content || '';
                          if (currentEditor === 'kindeditor') {
                              if (kindEditorObj) {
                                  kindEditorObj.html(field.value);
                              }
                          } else if (currentEditor === 'wangeditor') {
                              if (wangEditorObj) {
                                  wangEditorObj.setHtml(field.value);
                              }
                          } else if (currentEditor === 'vditor') {
                              if (vditorObj && vditorReady) {
                                  vditorObj.setValue(safeHtml2Md(field.value));
                                  rememberVditorState();
                              } else {
                                  pendingVditorHtml = safeHtml2Md(field.value);
                              }
                          }
                      }

                      function appendActivityPlanSectionsToEditor(sectionKeys) {
                          var field = document.getElementById(window.__courseeditConfig.mcontentId);
                          if (!field) {
                              return;
                          }

                          syncContent();
                          var existingContent = field.value || '';
                          var appendedContent = buildActivityPlanApplyBlocks(sectionKeys);
                          if (!appendedContent) {
                              return;
                          }

                          if (existingContent && !/[\r\n]$/.test(existingContent)) {
                              existingContent += '\n';
                          }
                          appendedContent = existingContent ? ('\n' + appendedContent) : appendedContent;
                          field.value = existingContent + appendedContent;
                          setCourseEditContentValue(field.value);
                      }

                      function applySelectedActivityPlanSections(sectionKeys) {
                          if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                               showCourseEditFeedbackModal('整课草案当前保持预览优先，本阶段不会自动写入学案正文。', 'info');
                              return;
                          }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft) {
                               showCourseEditFeedbackModal('请先生成或恢复活动计划草案', 'info');
                              return;
                          }

                          var sectionsToApply = sectionKeys && sectionKeys.length ? sectionKeys : getSelectedActivityPlanSections();
                          if (!confirmActivityPlanApply(sectionsToApply)) {
                              return;
                          }

                          appendActivityPlanSectionsToEditor(sectionsToApply);
                      }

                      function publishActivityPlan() {
                          if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                               publishFullLessonDraft();
                               return;
                           }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft) {
                               showCourseEditFeedbackModal('请先生成或恢复活动计划草案', 'info');
                              return;
                          }

                          var selectedSections = getSelectedActivityPlanSections();
                          if (!selectedSections.length) {
                               showCourseEditFeedbackModal('请至少选择一个要写入学案的章节', 'info');
                              return;
                          }

                          var elements = getActivityPlanElements();
                          var topic = elements.topic ? elements.topic.value.trim() : '';
                          if (!topic) {
                               showCourseEditFeedbackModal('请输入主题或知识点', 'info');
                              if (elements.topic) {
                                  elements.topic.focus();
                              }
                              return;
                          }

                          var publishToggle = document.getElementById('activity-plan-publish-toggle');
                          var publishToStudents = publishToggle ? !!publishToggle.checked : false;
                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success && res.data) {
                                          setCourseEditContentValue(res.data.updatedCourseContent || '');
                                           showCourseEditFeedbackModal(res.data.publishedToStudents ? '活动计划已同步发布给学生。' : '活动计划已保存，当前仍对学生隐藏。', 'success');
                                        } else {
                                           showCourseEditFeedbackModal(res.msg || '发布活动计划失败', 'error');
                                        }
                                    } catch (e) {
                                       showCourseEditFeedbackModal('发布活动计划返回解析失败', 'error');
                                    }
                                } else {
                                   showCourseEditFeedbackModal('发布活动计划失败，状态码：' + xhr.status, 'error');
                                }
                          };

                           xhr.send('action=activityPlanPublish'
                               + '&cid=' + encodeURIComponent(cid)
                               + '&topic=' + encodeURIComponent(topic)
                               + '&publishToStudents=' + encodeURIComponent(publishToStudents ? 'true' : 'false')
                               + '&selectedSections=' + encodeURIComponent(JSON.stringify(selectedSections))
                               + '&currentDraft=' + encodeURIComponent(JSON.stringify(lastActivityPlanDraftResponse.draft || {})));
                       }

                      function publishFullLessonDraft() {
                          if (!lastFullLessonDraftResponse || !lastFullLessonDraftResponse.draft) {
                               showCourseEditFeedbackModal('请先生成或恢复整课草案', 'info');
                              return;
                          }

                          var elements = getActivityPlanElements();
                          var topic = elements.topic ? elements.topic.value.trim() : '';
                          if (!topic) {
                               showCourseEditFeedbackModal('请输入主题或知识点', 'info');
                              if (elements.topic) {
                                  elements.topic.focus();
                              }
                              return;
                          }

                          var publishToggle = document.getElementById('activity-plan-publish-toggle');
                          var publishToStudents = publishToggle ? !!publishToggle.checked : false;
                          var confirmText = publishToStudents
                              ? '确认发布当前整课草案并同步给学生吗？系统会按环节顺序创建或更新对应活动。'
                              : '确认发布当前整课草案吗？系统会创建或更新对应活动，但暂时对学生隐藏。';
                          if (!window.confirm(confirmText)) {
                              return;
                          }

                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success && res.data) {
                                          setCourseEditContentValue(res.data.updatedCourseContent || '');
                                          var publishedBlocks = res.data.publishedBlocks || [];
                                           showCourseEditFeedbackModal((res.data.publishedToStudents ? '整课草案已发布给学生。' : '整课草案已发布，当前仍对学生隐藏。') + ' 本次共处理 ' + publishedBlocks.length + ' 个环节。', 'success');
                                        } else {
                                           showCourseEditFeedbackModal(res.msg || '整课草案发布失败', 'error');
                                        }
                                    } catch (e) {
                                       showCourseEditFeedbackModal('整课草案发布返回解析失败', 'error');
                                    }
                                } else {
                                   showCourseEditFeedbackModal('整课草案发布失败，状态码：' + xhr.status, 'error');
                                }
                          };

                          xhr.send('action=fullLessonPublish'
                              + '&cid=' + encodeURIComponent(cid)
                              + '&topic=' + encodeURIComponent(topic)
                              + '&publishToStudents=' + encodeURIComponent(publishToStudents ? 'true' : 'false')
                              + '&currentDraft=' + encodeURIComponent(JSON.stringify(lastFullLessonDraftResponse.draft || {})));
                      }

                      function collectCurrentActivityPlanDraftPayload() {
                          if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                              var fullLessonRequestContext = buildActivityPlanRequestContext();
                              return {
                                  topic: fullLessonRequestContext.topic,
                                  grade: fullLessonRequestContext.grade,
                                  duration: fullLessonRequestContext.duration,
                                  teachingGoals: fullLessonRequestContext.teachingGoals,
                                  existingCourseContent: fullLessonRequestContext.existingCourseContent,
                                  currentDraft: JSON.stringify(lastFullLessonDraftResponse.draft || {}),
                                  draftType: 'fullLesson'
                              };
                          }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft) {
                              return null;
                          }

                          var requestContext = buildActivityPlanRequestContext();
                          return {
                               topic: requestContext.topic,
                               grade: requestContext.grade,
                               duration: requestContext.duration,
                               teachingGoals: requestContext.teachingGoals,
                               existingCourseContent: requestContext.existingCourseContent,
                               currentDraft: JSON.stringify(lastActivityPlanDraftResponse.draft || {}),
                               draftType: 'activityPlan'
                          };
                      }

                      function saveCurrentActivityPlanDraft() {
                          var payload = collectCurrentActivityPlanDraftPayload();
                          if (!payload) {
                               showCourseEditFeedbackModal('当前没有可保存的活动计划草案', 'info');
                              return;
                          }

                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success) {
                                          setActivityPlanDraftStatus(true, new Date().toISOString().slice(0, 19));
                                           showCourseEditFeedbackModal('草案已保存', 'success');
                                       } else {
                                           showCourseEditFeedbackModal(res.msg || '保存草案失败', 'error');
                                       }
                                   } catch (e) {
                                       showCourseEditFeedbackModal('保存草案返回解析失败', 'error');
                                   }
                               } else {
                                   showCourseEditFeedbackModal('保存草案失败，状态码：' + xhr.status, 'error');
                               }
                          };

                          xhr.send('action=' + encodeURIComponent(payload.draftType === 'fullLesson' ? 'fullLessonSaveDraft' : 'activityPlanSaveDraft')
                               + '&cid=' + encodeURIComponent(cid)
                               + '&topic=' + encodeURIComponent(payload.topic)
                               + '&grade=' + encodeURIComponent(payload.grade)
                               + '&duration=' + encodeURIComponent(payload.duration)
                               + '&teachingGoals=' + encodeURIComponent(payload.teachingGoals)
                              + '&existingCourseContent=' + encodeURIComponent(payload.existingCourseContent)
                              + '&currentDraft=' + encodeURIComponent(payload.currentDraft));
                      }

                      function applyLoadedActivityPlanDraft(data) {
                          var elements = getActivityPlanElements();
                          if (!data || !data.draft || !elements.topic) {
                              return;
                          }

                          elements.topic.value = data.topic || '';
                          if (elements.grade) {
                              elements.grade.value = data.grade || '';
                          }
                          if (elements.duration) {
                              elements.duration.value = data.duration || '';
                          }
                          if (elements.goals) {
                              elements.goals.value = data.teachingGoals || '';
                          }

                          renderActivityPlanDraft({
                              providerDisplayName: '已保存草案',
                              skillName: '继续编辑',
                              draft: data.draft
                          });
                          setActivityPlanDraftStatus(true, data.updatedAt || '');
                      }

                      function resumeSavedActivityPlanDraft() {
                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success && res.data) {
                                          applyLoadedActivityPlanDraft(res.data);
                                      } else {
                                           showCourseEditFeedbackModal(res.msg || '恢复草案失败', 'error');
                                       }
                                   } catch (e) {
                                       showCourseEditFeedbackModal('恢复草案返回解析失败', 'error');
                                   }
                               } else {
                                   showCourseEditFeedbackModal('恢复草案失败，状态码：' + xhr.status, 'error');
                               }
                          };

                          xhr.send('action=fullLessonLoadDraft&cid=' + encodeURIComponent(cid));
                      }

                      function deleteSavedActivityPlanDraft(callback) {
                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success) {
                                          setActivityPlanDraftStatus(false, '');
                                          if (callback) {
                                              callback(true);
                                          }
                                      } else if (callback) {
                                          callback(false, res.msg || '删除草案失败');
                                      }
                                  } catch (e) {
                                      if (callback) {
                                          callback(false, '删除草案返回解析失败');
                                      }
                                  }
                              } else if (callback) {
                                  callback(false, '删除草案失败，状态码：' + xhr.status);
                              }
                          };

                          xhr.send('action=fullLessonDeleteDraft&cid=' + encodeURIComponent(cid));
                      }

                      function checkSavedActivityPlanDraftStatus(callback) {
                          var xhr = new XMLHttpRequest();
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success && res.data) {
                                          setActivityPlanDraftStatus(!!res.data.hasDraft, res.data.updatedAt || '');
                                          if (callback) {
                                              callback({ hasDraft: !!res.data.hasDraft, updatedAt: res.data.updatedAt || '' });
                                          }
                                      } else if (callback) {
                                          callback({ hasDraft: false, updatedAt: '' });
                                      }
                                  } catch (e) {
                                      if (callback) {
                                          callback({ hasDraft: activityPlanDraftStatus.hasDraft, updatedAt: activityPlanDraftStatus.updatedAt || '' });
                                      }
                                  }
                              } else if (callback) {
                                  callback({ hasDraft: activityPlanDraftStatus.hasDraft, updatedAt: activityPlanDraftStatus.updatedAt || '' });
                              }
                          };

                          xhr.send('action=fullLessonDraftStatus&cid=' + encodeURIComponent(cid));
                      }

                      function maybeHandleSavedDraftBeforeGenerate(requestContext, continueGenerate) {
                          checkSavedActivityPlanDraftStatus(function (status) {
                              if (!status || !status.hasDraft) {
                                  continueGenerate();
                                  return;
                              }

                              var keepEditing = window.confirm('当前课程已有已保存整课草案。选择“确定”将继续上次草案，选择“取消”将替换旧草案并重新生成。');
                              if (keepEditing) {
                                  resumeSavedActivityPlanDraft();
                                  return;
                              }

                              deleteSavedActivityPlanDraft(function (success, msg) {
                                  if (!success) {
                                       showCourseEditFeedbackModal(msg || '替换旧草案失败', 'error');
                                       return;
                                   }

                                  continueGenerate();
                              });
                          });
                      }

                      function buildActivityPlanRequestContext() {
                          var elements = getActivityPlanElements();
                          var topic = elements.topic ? elements.topic.value.trim() : '';
                          var gradeValue = elements.grade ? elements.grade.value.trim() : '';
                          if (!gradeValue) {
                              gradeValue = getDefaultCourseEditGrade();
                              if (elements.grade) {
                                  elements.grade.value = gradeValue;
                              }
                          }

                          return {
                              topic: topic,
                              grade: gradeValue,
                              duration: elements.duration ? elements.duration.value.trim() : '',
                              teachingGoals: elements.goals ? elements.goals.value.trim() : '',
                              existingCourseContent: getCourseEditContentValue()
                          };
                      }

                      function regenerateActivityPlanSection(sectionTarget) {
                          if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                              return;
                          }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft) {
                              return;
                          }

                          if (!activityPlanSectionStates[sectionTarget] || getActivityPlanSectionState(sectionTarget).isLoading) {
                              return;
                          }

                          var requestContext = buildActivityPlanRequestContext();
                          if (!requestContext.topic) {
                               showCourseEditFeedbackModal('请输入主题或知识点', 'info');
                              var elements = getActivityPlanElements();
                              if (elements.topic) {
                                  elements.topic.focus();
                              }
                              return;
                          }

                          setActivityPlanSectionState(sectionTarget, true, '');
                          renderActivityPlanDraft(lastActivityPlanDraftResponse);

                          var previousResponse = lastActivityPlanDraftResponse;
                          var xhr = new XMLHttpRequest();
                          xhr.timeout = 125000;
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText);
                                      if (res.success && res.data && res.data.draft) {
                                          setActivityPlanSectionState(sectionTarget, false, '');
                                          lastActivityPlanDraftResponse = res.data;
                                          renderActivityPlanDraft(lastActivityPlanDraftResponse);
                                      } else {
                                          setActivityPlanSectionState(sectionTarget, false, (res.msg || '本节重生成失败，请稍后重试。'));
                                          lastActivityPlanDraftResponse = previousResponse;
                                          renderActivityPlanDraft(lastActivityPlanDraftResponse);
                                      }
                                  } catch (e) {
                                      setActivityPlanSectionState(sectionTarget, false, '本节返回结果解析失败，请稍后重试。');
                                      lastActivityPlanDraftResponse = previousResponse;
                                      renderActivityPlanDraft(lastActivityPlanDraftResponse);
                                  }
                              } else {
                                  setActivityPlanSectionState(sectionTarget, false, '本节请求失败，状态码：' + xhr.status);
                                  lastActivityPlanDraftResponse = previousResponse;
                                  renderActivityPlanDraft(lastActivityPlanDraftResponse);
                              }
                          };

                          xhr.onerror = function () {
                              setActivityPlanSectionState(sectionTarget, false, '本节网络异常，未能连接活动计划接口。');
                              lastActivityPlanDraftResponse = previousResponse;
                              renderActivityPlanDraft(lastActivityPlanDraftResponse);
                          };

                          xhr.ontimeout = function () {
                              setActivityPlanSectionState(sectionTarget, false, '本节重生成超时，请稍后重试。');
                              lastActivityPlanDraftResponse = previousResponse;
                              renderActivityPlanDraft(lastActivityPlanDraftResponse);
                          };

                          xhr.send('action=activityPlanRegenerateSection'
                              + '&topic=' + encodeURIComponent(requestContext.topic)
                              + '&grade=' + encodeURIComponent(requestContext.grade)
                              + '&duration=' + encodeURIComponent(requestContext.duration)
                              + '&teachingGoals=' + encodeURIComponent(requestContext.teachingGoals)
                              + '&existingCourseContent=' + encodeURIComponent(requestContext.existingCourseContent)
                              + '&sectionTarget=' + encodeURIComponent(sectionTarget)
                               + '&currentDraft=' + encodeURIComponent(JSON.stringify(previousResponse.draft || {})));
                       }

                      function regenerateFullLessonBlock(blockKey) {
                          if (!lastFullLessonDraftResponse || !lastFullLessonDraftResponse.draft) {
                              return;
                          }

                          if (!blockKey || getFullLessonBlockState(blockKey).isLoading) {
                              return;
                          }

                          var requestContext = buildActivityPlanRequestContext();
                          if (!requestContext.topic) {
                               showCourseEditFeedbackModal('请输入主题或知识点', 'info');
                              var elements = getActivityPlanElements();
                              if (elements.topic) {
                                  elements.topic.focus();
                              }
                              return;
                          }

                          var previousResponse = lastFullLessonDraftResponse;
                          setFullLessonBlockState(blockKey, true, '');
                          renderActivityPlanDraft(lastFullLessonDraftResponse);

                          var xhr = new XMLHttpRequest();
                          xhr.timeout = 125000;
                          xhr.open('POST', 'aiprovider_api.ashx', true);
                          xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                          xhr.onreadystatechange = function () {
                              if (xhr.readyState !== 4) {
                                  return;
                              }

                              if (xhr.status === 200) {
                                  try {
                                      var res = JSON.parse(xhr.responseText || '{}');
                                      if (res.success && res.data && res.data.draft) {
                                          setFullLessonBlockState(blockKey, false, '');
                                          lastFullLessonDraftResponse = res.data;
                                          renderActivityPlanDraft(lastFullLessonDraftResponse);
                                      } else {
                                          setFullLessonBlockState(blockKey, false, res.msg || '当前环节重生成失败，请稍后重试。');
                                          lastFullLessonDraftResponse = previousResponse;
                                          renderActivityPlanDraft(lastFullLessonDraftResponse);
                                      }
                                  } catch (e) {
                                      setFullLessonBlockState(blockKey, false, '当前环节返回结果解析失败，请稍后重试。');
                                      lastFullLessonDraftResponse = previousResponse;
                                      renderActivityPlanDraft(lastFullLessonDraftResponse);
                                  }
                              } else {
                                  setFullLessonBlockState(blockKey, false, '当前环节请求失败，状态码：' + xhr.status);
                                  lastFullLessonDraftResponse = previousResponse;
                                  renderActivityPlanDraft(lastFullLessonDraftResponse);
                              }
                          };

                          xhr.onerror = function () {
                              setFullLessonBlockState(blockKey, false, '当前环节网络异常，未能连接整课草案接口。');
                              lastFullLessonDraftResponse = previousResponse;
                              renderActivityPlanDraft(lastFullLessonDraftResponse);
                          };

                          xhr.ontimeout = function () {
                              setFullLessonBlockState(blockKey, false, '当前环节重生成超时，请稍后重试。');
                              lastFullLessonDraftResponse = previousResponse;
                              renderActivityPlanDraft(lastFullLessonDraftResponse);
                          };

                          xhr.send('action=fullLessonRegenerateBlock'
                              + '&cid=' + encodeURIComponent(cid)
                              + '&topic=' + encodeURIComponent(requestContext.topic)
                              + '&grade=' + encodeURIComponent(requestContext.grade)
                              + '&duration=' + encodeURIComponent(requestContext.duration)
                              + '&teachingGoals=' + encodeURIComponent(requestContext.teachingGoals)
                              + '&existingCourseContent=' + encodeURIComponent(requestContext.existingCourseContent)
                              + '&blockKey=' + encodeURIComponent(blockKey)
                              + '&currentDraft=' + encodeURIComponent(JSON.stringify(previousResponse.draft || {})));
                      }

                     function buildActivityPlanCopyText() {
                         if (lastFullLessonDraftResponse && lastFullLessonDraftResponse.draft) {
                             var fullLessonDraft = lastFullLessonDraftResponse.draft;
                             var lessonLines = [];
                             lessonLines.push('【整课主题】');
                             lessonLines.push(fullLessonDraft.topic || '');
                             lessonLines.push('');
                             lessonLines.push('【整课概述】');
                             lessonLines.push(fullLessonDraft.lessonSummary || '');
                             lessonLines.push('');
                             lessonLines.push('【总时长】');
                             lessonLines.push(fullLessonDraft.totalMinutes || '');
                             lessonLines.push('');
                             lessonLines.push('【课堂环节】');

                             var fullLessonBlocks = fullLessonDraft.blocks || [];
                             for (var blockIndex = 0; blockIndex < fullLessonBlocks.length; blockIndex++) {
                                 var lessonBlock = fullLessonBlocks[blockIndex] || {};
                                 lessonLines.push((lessonBlock.sort || (blockIndex + 1)) + '. ' + (lessonBlock.title || '未命名环节'));
                                 lessonLines.push('活动类型：' + getBlockTypeDisplayName(lessonBlock.blockType));
                                 lessonLines.push('教学目的：' + (lessonBlock.teachingPurpose || ''));
                                 lessonLines.push('课堂位置：' + (lessonBlock.lessonPosition || ''));
                                 lessonLines.push('预计时长：' + (lessonBlock.minutes || ''));
                                 lessonLines.push('教师活动：' + (lessonBlock.teacherAction || ''));
                                 lessonLines.push('学生活动：' + (lessonBlock.studentAction || ''));
                                 lessonLines.push('学习材料：' + ((lessonBlock.materials || []).join('、')));
                                 lessonLines.push('评价关注点：' + (lessonBlock.assessmentFocus || ''));
                                 appendTypedPreviewCopyLines(lessonLines, lessonBlock);
                                 lessonLines.push('');
                             }

                             return lessonLines.join('\n').trim();
                         }

                          if (!lastActivityPlanDraftResponse || !lastActivityPlanDraftResponse.draft) {
                              return '';
                          }

                         var draft = lastActivityPlanDraftResponse.draft;
                         var sections = [];
                         sections.push('【教学目标】\n' + (draft.teachingGoals || []).join('\n'));

                         var steps = draft.activitySteps || [];
                         var stepLines = [];
                         for (var i = 0; i < steps.length; i++) {
                             var step = steps[i] || {};
                             stepLines.push((i + 1) + '. ' + (step.title || ''));
                             stepLines.push('时长：' + (step.minutes || ''));
                             stepLines.push('教师活动：' + (step.teacherAction || ''));
                             stepLines.push('学生活动：' + (step.studentAction || ''));
                             stepLines.push('互动方式：' + (step.interactionMethod || ''));
                             stepLines.push('资源建议：' + (step.resourceSuggestion || ''));
                             stepLines.push('评价检查：' + (step.assessmentCheck || ''));
                             stepLines.push('');
                         }
                         sections.push('【活动步骤】\n' + stepLines.join('\n').trim());
                         sections.push('【教学资源】\n' + (draft.resources || []).join('\n'));
                         sections.push('【评价设计】\n' + (draft.assessment || []).join('\n'));
                         sections.push('【教师提醒】\n' + (draft.teacherReminder || ''));
                          return sections.join('\n\n').trim();
                      }

                      function appendTypedPreviewCopyLines(lines, lessonBlock) {
                          var previewItems = buildActivityPlanPreviewItems(lessonBlock);
                          if (!previewItems.length) {
                              return;
                          }

                            lines.push('已有活动摘要：');
                            for (var i = 0; i < previewItems.length; i++) {
                              var item = previewItems[i] || {};
                              if (!item.value) {
                                  continue;
                              }

                                lines.push(item.label + '：' + item.value);
                            }

                           if (lessonBlock && lessonBlock.guidedInquiry && lessonBlock.guidedInquiry.steps && lessonBlock.guidedInquiry.steps.length) {
                               lines.push('探究步骤：');
                               for (var j = 0; j < lessonBlock.guidedInquiry.steps.length; j++) {
                                   var inquiryStep = lessonBlock.guidedInquiry.steps[j] || {};
                                   lines.push((inquiryStep.sort || (j + 1)) + '. ' + (inquiryStep.title || '') + '：' + (inquiryStep.prompt || ''));
                               }
                           }
                       }

                    function toggleActivityPlanFields() {
                        var elements = getActivityPlanElements();
                        if (!elements.fields || !elements.toggle) {
                            return;
                        }

                        var expanded = elements.fields.style.display !== 'none';
                        elements.fields.style.display = expanded ? 'none' : 'block';
                        elements.toggle.innerText = expanded ? '展开可选信息' : '收起可选信息';
                    }

                    function getCourseEditContentValue() {
                        syncContent();
                        var field = document.getElementById(window.__courseeditConfig.mcontentId);
                        return field ? (field.value || '') : '';
                    }

                    function getDefaultCourseEditGrade() {
                        var gradeSelector = document.getElementById(window.__courseeditConfig.gradeId);
                        if (!gradeSelector) {
                            return '';
                        }

                        var selectedText = '';
                        if (gradeSelector.selectedIndex >= 0 && gradeSelector.options[gradeSelector.selectedIndex]) {
                            selectedText = gradeSelector.options[gradeSelector.selectedIndex].text;
                        }

                        return (selectedText || gradeSelector.value || '').trim();
                    }

                    function setActivityPlanProgress(percent, text, note) {
                        var progressWrap = document.getElementById('activity-plan-progress-wrap');
                        var progressBar = document.getElementById('activity-plan-progress-bar');
                        var progressText = document.getElementById('activity-plan-progress-text');
                        var progressPercent = document.getElementById('activity-plan-progress-percent');
                        var progressNote = document.getElementById('activity-plan-progress-note');
                        if (!progressWrap || !progressBar || !progressText || !progressPercent || !progressNote) {
                            return;
                        }

                        progressWrap.style.display = 'block';
                        progressBar.style.width = percent + '%';
                        progressText.innerText = text;
                        progressPercent.innerText = percent + '%';
                        progressNote.innerText = note || '';
                    }

                    function resetActivityPlanProgress() {
                        setActivityPlanProgress(0, '准备生成', '输入主题后，系统会调用默认 AI Provider 生成活动计划。');
                    }

                    function setActivityPlanLoading(isLoading) {
                        var elements = getActivityPlanElements();
                        if (!elements.button || !elements.buttonText || !elements.loading) {
                            return;
                        }

                        elements.button.disabled = isLoading;
                        elements.buttonText.innerText = isLoading ? '正在生成...' : '生成活动计划';
                        elements.loading.style.display = isLoading ? 'block' : 'none';
                    }

                     function generateActivityPlan() {
                         var elements = getActivityPlanElements();
                         if (!elements.topic || !elements.result) {
                             return;
                         }

                         var topic = elements.topic.value.trim();
                         if (!topic) {
                              showCourseEditFeedbackModal('请输入主题或知识点', 'info');
                             elements.topic.focus();
                             return;
                         }

                          var requestContext = buildActivityPlanRequestContext();
                          var runGenerateRequest = function () {
                              setActivityPlanLoading(true);
                              clearActivityPlanResult();
                              renderActivityPlanPlaceholder('生成中，整课草案完成后会显示在这里。');
                              setActivityPlanProgress(10, '正在提交请求', '已发送主题、结构化字段和当前学案内容。');

                              var xhr = new XMLHttpRequest();
                              xhr.timeout = 125000;
                              xhr.open('POST', 'aiprovider_api.ashx', true);
                              xhr.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                              xhr.onreadystatechange = function () {
                                  if (xhr.readyState === 2) {
                                      setActivityPlanProgress(45, '服务端处理中', '活动计划助手正在整理整课活动方案。');
                                      return;
                                  }
                                  if (xhr.readyState === 3) {
                                      setActivityPlanProgress(75, '正在整理结果', '已收到返回数据，正在整理整课环节卡片。');
                                      return;
                                  }
                                  if (xhr.readyState !== 4) {
                                      return;
                                  }

                                  setActivityPlanLoading(false);
                                  if (xhr.status === 200) {
                                      try {
                                          var res = JSON.parse(xhr.responseText);
                                          if (res.success) {
                                              renderActivityPlanDraft(res.data || null);
                                              setActivityPlanProgress(100, '生成完成', '已生成整课预览草案，当前不会自动写入学案内容。');
                                          } else {
                                              clearActivityPlanResult();
                                              setActivityPlanProgress(100, '生成失败', res.msg || 'AI Provider 返回错误，请稍后重试。');
                                               showCourseEditFeedbackModal(res.msg || '生成失败', 'error');
                                           }
                                       } catch (e) {
                                           clearActivityPlanResult();
                                           setActivityPlanProgress(100, '解析失败', '响应格式不符合预期。');
                                           showCourseEditFeedbackModal('解析响应失败', 'error');
                                       }
                                   } else {
                                       clearActivityPlanResult();
                                       setActivityPlanProgress(100, '请求失败', '接口请求未成功完成，请检查网络或服务端状态。');
                                       showCourseEditFeedbackModal('请求失败，状态码：' + xhr.status, 'error');
                                   }
                               };

                              xhr.onerror = function () {
                                  setActivityPlanLoading(false);
                                  clearActivityPlanResult();
                                  setActivityPlanProgress(100, '网络异常', '未能连接到活动计划接口。');
                                   showCourseEditFeedbackModal('网络异常，无法连接活动计划接口', 'error');
                               };

                              xhr.ontimeout = function () {
                                  setActivityPlanLoading(false);
                                  clearActivityPlanResult();
                                  setActivityPlanProgress(100, '请求超时', '活动计划生成超过 125 秒未返回。');
                                   showCourseEditFeedbackModal('请求超时，请稍后重试', 'error');
                               };

                              xhr.send('action=fullLessonGenerate'
                                  + '&cid=' + encodeURIComponent(cid)
                                  + '&topic=' + encodeURIComponent(topic)
                                  + '&grade=' + encodeURIComponent(requestContext.grade)
                                  + '&duration=' + encodeURIComponent(requestContext.duration)
                                  + '&teachingGoals=' + encodeURIComponent(requestContext.teachingGoals)
                                  + '&existingCourseContent=' + encodeURIComponent(requestContext.existingCourseContent));
                          };

                          maybeHandleSavedDraftBeforeGenerate(requestContext, runGenerateRequest);
                      }

                     function copyActivityPlanResult() {
                         var text = buildActivityPlanCopyText();
                         if (!text) {
                              showCourseEditFeedbackModal('没有可复制的内容', 'info');
                              return;
                          }

                         navigator.clipboard.writeText(text).then(function () {
                            showCourseEditFeedbackModal('已复制到剪贴板', 'success');
                         }, function () {
                             showCourseEditFeedbackModal('复制失败，请手动复制', 'error');
                         });
                     }

                     window.toggleCourseEditPlanPanel = toggleCourseEditPlanPanel;

                     window.__courseeditTestHooks = window.__courseeditTestHooks || {};
                    window.__courseeditTestHooks.computeEditorSyncState = computeEditorSyncState;
                    window.__courseeditTestHooks.applyEditorSyncState = applyEditorSyncState;
                    window.__courseeditTestHooks.collectEditorSyncState = collectEditorSyncState;
                    window.__courseeditTestHooks.syncEditorsBeforeSubmit = syncEditorsBeforeSubmit;
                    window.__courseeditTestHooks.switchEditor = switchEditor;
                    window.__courseeditTestHooks.wireUnifiedSubmitSync = wireUnifiedSubmitSync;
                    window.__courseeditTestHooks.setCourseEditContentValue = setCourseEditContentValue;
                    window.__courseeditTestHooks.setCurrentEditor = function (editorType) {
                        currentEditor = editorType;
                    };
                    window.__courseeditTestHooks.setVditorReady = function (ready) {
                        vditorReady = !!ready;
                    };
                     window.__courseeditTestHooks.setEditorInstances = function (instances) {
                        instances = instances || {};
                        if (Object.prototype.hasOwnProperty.call(instances, 'kindEditor')) {
                            kindEditorObj = instances.kindEditor;
                        }
                        if (Object.prototype.hasOwnProperty.call(instances, 'wangEditor')) {
                            wangEditorObj = instances.wangEditor;
                        }
                        if (Object.prototype.hasOwnProperty.call(instances, 'vditor')) {
                             vditorObj = instances.vditor;
                         }
                     };
                     window.__courseeditTestHooks.showCourseEditFeedbackModal = showCourseEditFeedbackModal;
                     window.__courseeditTestHooks.closeCourseEditFeedbackModal = closeCourseEditFeedbackModal;
                     window.__courseeditTestHooks.toggleCourseEditPlanPanel = toggleCourseEditPlanPanel;

(function(){
        var config = window.__courseeditConfig || {};
        if (window.LearnSiteCourseBanner) {
            window.LearnSiteCourseBanner.init({
                triggerId: config.heroEditLinkId,
                targetId: config.shellId || 'EditShell',
                hiddenBannerUrlId: config.hiddenBannerUrlId,
                hiddenCourseId: config.hiddenCourseId,
                linkId: config.hLbannerId
            });
        }
        initializeCourseEditFeedbackModal();
        wireUnifiedSubmitSync();
        resetActivityPlanProgress();
        checkSavedActivityPlanDraftStatus();
        toggleCourseEditPlanPanel(false);
        showCourseEditPageFeedbackFromServer();
    })();
