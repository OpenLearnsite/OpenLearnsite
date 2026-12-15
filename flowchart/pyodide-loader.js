/*!
 * Pyodide 引擎加载与运行辅助（标准画板 flowchart/index.html 使用）
 * 浏览器里挂到 window.FCPythonLoader；单元测试可直接按文件加载。
 * 通过 createPythonRuntime 注入日志、stdout/stderr 和 input，便于页面复用与后续扩展库。
 */
(function (global, factory) {
  var api = factory(global);
  global.FCPythonLoader = api;
  if (typeof module !== 'undefined' && module && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis, function (global) {
  'use strict';

  function withSlash(u) {
    u = String(u || '../pyodide/');
    return u.charAt(u.length - 1) === '/' ? u : u + '/';
  }

  function defaultLoadScript(url) {
    return new Promise(function (resolve, reject) {
      if (!global.document || !global.document.head) {
        reject(new Error('没有浏览器环境，无法加载 ' + url));
        return;
      }
      var s = global.document.createElement('script');
      s.src = url;
      s.onload = function () { resolve(); };
      s.onerror = function () { reject(new Error('没有找到 ' + url + '（站点要有 pyodide 文件夹）')); };
      global.document.head.appendChild(s);
    });
  }

  /* 取回引擎模块源码。有的站点（IIS / XSP）不把 .mjs 当脚本类型返回，
     浏览器会拒绝动态 import，这里先拿到文本，再由调用方包成 blob 模块。 */
  function defaultFetchText(url) {
    return Promise.resolve(global.fetch(url, { cache: 'force-cache' })).then(function (res) {
      if (!res.ok) throw new Error('HTTP ' + res.status);
      return res.text();
    });
  }

  function defaultImportModule(url) {
    return import(/* webpackIgnore: true */ url);
  }

  function defaultCreateObjectUrl(text) {
    return global.URL.createObjectURL(new global.Blob([text], { type: 'text/javascript' }));
  }

  function defaultRevokeObjectUrl(url) {
    try { global.URL.revokeObjectURL(url); } catch (e) { /* 忽略 */ }
  }

  /* 判断是不是「引擎模块没能按脚本加载」这一类错误（站点的 MIME 配置或缓存导致） */
  function isModuleLoadError(e) {
    var msg = String((e && e.message) || e || '');
    return /dynamically imported module|Failed to fetch|error loading dynamically|Importing a module script failed|MIME type|not a valid JavaScript module/i.test(msg);
  }

  /**
   * 创建一套 Python 运行时。
   * options:
   *   base        pyodide 文件夹（默认 ../pyodide/）
   *   packages    初始扩展库（如 ['numpy']）
   *   log(msg)    进度/提示输出
   *   onStdout(text) / onStderr(text)  解码后的输出
   *   stdin()     返回 input() 的输入内容
   *   loadPyodide / loadScript  测试注入用，正常不传
   */
  /* 白名单外站经站内 PyProxy 抓取，绕开浏览器 CORS；与 api/PyProxy.ashx 保持一致 */
  var PROXY_HOSTS = ['baidu.com', 'bing.com', 'qq.com', '163.com', 'sina.com.cn', 'sohu.com', 'w3school.com.cn', 'example.com', 'python.org'];
  var proxyInstalled = false;

  function isProxyHost(host) {
    host = String(host || '').toLowerCase();
    for (var i = 0; i < PROXY_HOSTS.length; i++) {
      var d = PROXY_HOSTS[i];
      if (host === d || host.slice(-(d.length + 1)) === '.' + d) return true;
    }
    return false;
  }

  function proxyUrlFor(abs) {
    return new global.URL('../api/PyProxy.ashx?url=' + encodeURIComponent(abs.href), global.location.href).href;
  }

  function shouldProxy(method, abs) {
    return String(method || 'GET').toUpperCase() === 'GET' &&
      (abs.protocol === 'http:' || abs.protocol === 'https:') &&
      abs.origin !== global.location.origin &&
      isProxyHost(abs.hostname);
  }

  function installProxyRewrite() {
    if (proxyInstalled || !global.location) return;
    proxyInstalled = true;

    /* 新版 Pyodide 的 requests 走 urllib3 的 fetch 传输 */
    if (global.fetch) {
      var origFetch = global.fetch;
      global.fetch = function (input, init) {
        try {
          var isReq = (typeof global.Request !== 'undefined') && (input instanceof global.Request);
          var url = isReq ? input.url : String(input);
          var method = (init && init.method) || (isReq ? input.method : 'GET');
          var abs = new global.URL(url, global.location.href);
          if (shouldProxy(method, abs)) {
            var proxy = proxyUrlFor(abs);
            if (isReq) return origFetch.call(this, new global.Request(proxy, input));
            return origFetch.call(this, proxy, init);
          }
        } catch (e) { }
        return origFetch.apply(this, arguments);
      };
    }

    /* 兼容 pyodide-http 的同步 XMLHttpRequest 传输 */
    if (global.XMLHttpRequest) {
      var proto = global.XMLHttpRequest.prototype;
      var origOpen = proto.open;
      proto.open = function (method, url) {
        try {
          var abs = new global.URL(url, global.location.href);
          if (shouldProxy(method, abs)) {
            var args = Array.prototype.slice.call(arguments);
            args[1] = proxyUrlFor(abs);
            return origOpen.apply(this, args);
          }
        } catch (e) { }
        return origOpen.apply(this, arguments);
      };
    }
  }

  function createPythonRuntime(options) {
    var opts = options || {};
    var log = opts.log || function () {};
    var onStdout = opts.onStdout || function () {};
    var onStderr = opts.onStderr || function () {};
    var stdinHandler = opts.stdin || null;
    var loadScript = opts.loadScript || defaultLoadScript;
    var fetchText = opts.fetchText || defaultFetchText;
    var importModule = opts.dynamicImport || defaultImportModule;
    var createObjectUrl = opts.createObjectUrl || defaultCreateObjectUrl;
    var revokeObjectUrl = opts.revokeObjectUrl || defaultRevokeObjectUrl;
    var base = withSlash(opts.base);
    var packages = (opts.packages || []).filter(Boolean).slice();
    var runtime = { loaded: null, promise: null, scriptPromise: null, busy: false, base: base, packages: packages };

    function getLoader() {
      return opts.loadPyodide || global.loadPyodide;
    }

    /* 兜底加载：把 pyodide.asm.mjs 的源码取回来，包成 blob 模块再 import。
       这样即使站点把 .mjs 按 text/plain 返回，浏览器也能当脚本执行。
       wasm 与其它数据文件仍由 pyodide 通过 indexURL + locateFile 定位，不受影响。 */
    function makeBlobEngine() {
      var url = base + 'pyodide.asm.mjs';
      return Promise.resolve(fetchText(url)).then(function (text) {
        if (!text || typeof text !== 'string') throw new Error('没有取到 ' + url);
        var blobUrl = createObjectUrl(text);
        return Promise.resolve(importModule(blobUrl)).then(function (mod) {
          revokeObjectUrl(blobUrl);
          return (mod && mod.default) || mod;
        }, function (e) {
          revokeObjectUrl(blobUrl);
          throw e;
        });
      });
    }

    /* 只在第一次需要时把 pyodide.js 挂到页面上 */
    function ensureScript() {
      if (getLoader()) return Promise.resolve();
      if (runtime.scriptPromise) return runtime.scriptPromise;
      runtime.scriptPromise = Promise.resolve(loadScript(base + 'pyodide.js')).catch(function (e) {
        runtime.scriptPromise = null;
        throw e;
      });
      return runtime.scriptPromise;
    }

    function installStreams(py) {
      var decOut = new TextDecoder('utf-8'), decErr = new TextDecoder('utf-8');
      if (py.setStdout) {
        py.setStdout({
          raw: function (b) { onStdout(decOut.decode(new Uint8Array([b]), { stream: true })); }
        });
      }
      if (py.setStderr) {
        py.setStderr({
          raw: function (b) { onStderr(decErr.decode(new Uint8Array([b]), { stream: true })); }
        });
      }
      if (py.setStdin && stdinHandler) {
        py.setStdin({ stdin: function () { return stdinHandler(); } });
      }
    }

    /* requests 在浏览器里要通过 pyodide-http 把请求转成 fetch，否则没有 socket 权限 */
    var HTTP_HELPER = 'pyodide-http';
    function withHttpSupport(list) {
      var arr = (list || []).filter(Boolean);
      if (arr.indexOf('requests') >= 0 && arr.indexOf(HTTP_HELPER) < 0) arr.push(HTTP_HELPER);
      return arr;
    }
    function activateHttpSupport(py) {
      if (packages.indexOf('requests') < 0 || packages.indexOf(HTTP_HELPER) < 0) return;
      if (!py || typeof py.runPython !== 'function') return;
      try {
        installProxyRewrite();
        py.runPython('import pyodide_http; pyodide_http.patch_all()');
        log('✓ requests 已接入浏览器网络（pyodide-http）');
      } catch (e) {
        log('⚠ requests 网络补丁未启用：' + ((e && e.message) || e));
      }
    }

    /* 只初始化一次，之后复用；并发调用共用同一次加载 */
    function ensure() {
      if (runtime.loaded) return Promise.resolve(runtime.loaded);
      if (runtime.promise) return runtime.promise;
      runtime.promise = (async function () {
        if (global.location && global.location.protocol === 'file:') {
          throw new Error('双击直接打开（file://）时浏览器不允许加载本地 Python 引擎，请通过网站地址访问');
        }
        log('⏳ 正在加载 Python 引擎（首次需要几秒）…');
        await ensureScript();
        var loader = getLoader();
        if (!loader) throw new Error('Python 引擎没加载成功（找不到 ' + base + 'pyodide.js）');
        log('⏳ 正在初始化 CPython…');
        var py;
        try {
          py = await loader({ indexURL: base });
        } catch (e) {
          if (!isModuleLoadError(e)) throw e;
          // 站点没把 .mjs 当脚本返回时，浏览器会拒绝动态 import，这里换成 blob 模块重试
          log('⏳ 站点未把 .mjs 当作脚本返回，正在改用兼容方式加载引擎…');
          var engine;
          try {
            engine = await makeBlobEngine();
          } catch (e2) {
            throw new Error('Python 引擎加载失败：' + ((e2 && e2.message) || e2) +
              '（请确认站点上有完整的 pyodide 文件夹，pyodide.asm.mjs 能正常访问）');
          }
          py = await loader({ indexURL: base, createPyodideModule: engine });
        }
        runtime.loaded = py;
        installStreams(py);
        log('✓ Python ' + (py.version || '') + ' 就绪（完整语法 + 标准库）');
        var loadList = withHttpSupport(packages);
        if (loadList.length) {
          log('⏳ 正在加载扩展库：' + loadList.join('、') + ' …');
          await py.loadPackage(loadList, {
            messageCallback: function (m) { log(String(m)); }
          });
          loadList.forEach(function (n) { if (packages.indexOf(n) < 0) packages.push(n); });
          log('✓ 扩展库就绪');
        }
        activateHttpSupport(py);
        return py;
      })().catch(function (e) {
        runtime.promise = null;
        throw e;
      });
      return runtime.promise;
    }

    /* 后续功能可直接调用：FCPython.loadPackages(['numpy', 'matplotlib']) */
    function loadPackages(names) {
      return ensure().then(function (py) {
        var arr = withHttpSupport((names || []).filter(Boolean));
        var miss = arr.filter(function (n) { return packages.indexOf(n) < 0; });
        if (!miss.length) {
          activateHttpSupport(py);
          return py;
        }
        log('⏳ 正在加载扩展库：' + miss.join('、') + ' …');
        return py.loadPackage(miss).then(function () {
          Array.prototype.push.apply(packages, miss);
          log('✓ 扩展库就绪：' + miss.join('、'));
          activateHttpSupport(py);
          return py;
        });
      });
    }

    return { ensure: ensure, loadPackages: loadPackages, ensureScript: ensureScript, runtime: runtime };
  }

  /* 运行器：步数预算防死循环；traceback 里的 <程序> 帧行号与用户代码一一对应 */
  function pyRunnerSrc(codeVar) {
    var v = codeVar || '_fc_code';
    return [
      "import sys",
      "_budget = {'n': 2000000}",
      "def _tracer(frame, event, arg):",
      "    if frame.f_code.co_filename == '<程序>':",
      "        _budget['n'] -= 1",
      "        if _budget['n'] <= 0:",
      "            raise RuntimeError('运行步数超限（疑似死循环），已自动停止')",
      "        return _tracer",
      "    return None",
      "sys.settrace(_tracer)",
      "try:",
      "    exec(compile(" + v + ", '<程序>', 'exec'), globals())",
      "finally:",
      "    sys.settrace(None)"
    ].join('\n');
  }

  /* 只保留用户代码帧和最终错误，去掉 pyodide 内部调用栈 */
  function pruneTrace(msg) {
    var lines = String(msg).split('\n'), keep = [], skipNext = false, i;
    for (i = 0; i < lines.length; i++) {
      var L = lines[i];
      if (skipNext) {
        skipNext = false;
        if (/^\s/.test(L) && L.indexOf('<程序>') === -1) continue;
      }
      if (L.indexOf('<程序>') >= 0) {
        keep.push(L);
        if (i + 1 < lines.length) {
          var N = lines[i + 1];
          if (/^\s/.test(N) && N.indexOf('File ') === -1 && N.indexOf('_tracer') === -1) {
            if (!/^[\s~^]+$/.test(N)) keep.push(N);
            i++;
          }
        }
        continue;
      }
      if (/^\s*\^+\s*$/.test(L)) continue;
      if (/^[\s~^]+$/.test(L)) continue;
      if (/\.\.\.<\d+ lines>\.\.\./.test(L)) { skipNext = true; continue; }
      if (L.indexOf('/lib/python') >= 0 || L.indexOf('_pyodide') >= 0 ||
          L.indexOf('eval_code_async') >= 0 || L.indexOf('run_async') >= 0 ||
          L.indexOf('CodeRunner') >= 0 || L.indexOf('<exec>') >= 0 || L.indexOf('in _tracer') >= 0) {
        skipNext = true;
        continue;
      }
      keep.push(L);
    }
    return keep.join('\n').replace(/\n{3,}/g, '\n\n');
  }

  /* 把引擎的英文报错翻成学生看得懂的话 */
  function cleanTrace(s) {
    var t = String(s == null ? '' : s);
    var rules = [
      [/NetworkError:\s*Failed to execute 'send' on 'XMLHttpRequest'\s*:\s*Failed to load '`?([^'`\n]+)`?'[^\n]*/gi, '无法访问 $1：该网站不允许网页跨域读取（CORS 限制）'],
      [/Failed to execute 'send' on 'XMLHttpRequest'[^\n]*/gi, '网络请求被浏览器拦截（CORS 跨域限制）：网页不能直接读取其他网站'],
      [/Failed to load '`?([^'`\n]+)`?'/gi, '无法访问 $1：该网站不允许网页跨域读取（CORS 限制）'],
      [/NetworkError[^\n]*/gi, '网络请求被浏览器拦截（CORS 跨域限制）'],
      [/Failed to fetch[^\n]*/gi, '网络请求被浏览器拦截（CORS 跨域限制）'],
      [/pyodide\.ffi\.JsException:\s*/gi, ''],
      [/bad token T_OP[^\n]*/i, '有中文符号，请切换到英文输入法输入标点符号'],
      [/bad token T_[A-Za-z_]+[^\n]*/i, '有中文符号，请切换到英文输入法输入标点符号'],
      [/bad token\s*$/i, '有中文符号，请切换到英文输入法输入标点符号'],
      [/invalid character '([^']+)' \(U\+[0-9A-Fa-f]+\)/gi, '有中文符号「$1」，请切换到英文输入法输入标点符号'],
      [/bad input/gi, '这一行语法不对（检查括号、引号、冒号，以及缩进）'],
      [/unexpected EOF while parsing/gi, '代码没写完（可能有括号或引号没闭合）'],
      [/expected an indented block/gi, '这里应该缩进（通常是在 if/while/for 的下一行）'],
      [/unindent does not match any outer indentation level/gi, '缩进对不上（前面的空格数不一致）'],
      [/invalid syntax/gi, '语法不对'],
      [/name '([^']+)' is not defined/gi, '变量 $1 还没定义（先给它赋值，或检查拼写）'],
      [/is not defined/gi, '还没定义'],
      [/division by zero/gi, '除数不能是 0'],
      [/unsupported operand type/gi, '这两种类型不能这样运算'],
      [/object is not subscriptable/gi, '这个值不能用下标取元素'],
      [/list index out of range/gi, '下标超出范围了'],
      [/could not convert string to float: ''/gi, '你什么都没输入（需要一个数字）'],
      [/could not convert string to float: '([^']*)'/gi, '「$1」不是数字，请输入数字'],
      [/invalid literal for int\(\) with base 10: ''/gi, '你什么都没输入（需要一个整数）'],
      [/invalid literal for int\(\) with base 10: '([^']*)'/gi, '「$1」不是整数，请输入整数'],
      [/invalid literal for int[^\n]*/gi, '输入的不是整数'],
      [/could not convert string to float/gi, '输入的不是数字'],
      [/EOF while scanning/gi, '引号或括号没闭合']
    ];
    for (var i = 0; i < rules.length; i++) t = t.replace(rules[i][0], rules[i][1]);
    return t;
  }

  return {
    createPythonRuntime: createPythonRuntime,
    pyRunnerSrc: pyRunnerSrc,
    pruneTrace: pruneTrace,
    cleanTrace: cleanTrace
  };
});
