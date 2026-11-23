import { describe, it, expect, beforeEach, vi } from 'vitest';
import fs from 'node:fs';
import vm from 'node:vm';

function loadPyodideLoader() {
  const source = fs.readFileSync('flowchart/pyodide-loader.js', 'utf8');
  vm.runInThisContext(source, { filename: 'flowchart/pyodide-loader.js' });
  return window.FCPythonLoader;
}

function createFakePy(version) {
  return {
    version: version || '3.12.0',
    loadPackage: vi.fn(() => Promise.resolve()),
    streams: { stdout: null, stderr: null, stdin: null },
    setStdout(config) {
      this.streams.stdout = config;
    },
    setStderr(config) {
      this.streams.stderr = config;
    },
    setStdin(config) {
      this.streams.stdin = config;
    },
  };
}

describe('FCPythonLoader.createPythonRuntime', () => {
  beforeEach(() => {
    delete window.FCPythonLoader;
    delete window.loadPyodide;
  });

  it('规范化 pyodide 目录并带默认扩展库为空', () => {
    const loader = loadPyodideLoader();

    const env = loader.createPythonRuntime({ base: '../pyodide' });
    expect(env.runtime.base).toBe('../pyodide/');
    expect(env.runtime.packages).toEqual([]);
    expect(env.runtime.busy).toBe(false);

    const defaults = loader.createPythonRuntime();
    expect(defaults.runtime.base).toBe('../pyodide/');
  });

  it('ensureScript 只向页面注入一次 pyodide.js', async () => {
    const loader = loadPyodideLoader();
    const loadScript = vi.fn(() => Promise.resolve());

    const env = loader.createPythonRuntime({ base: './py/', loadScript });
    await env.ensureScript();
    await env.ensureScript();

    expect(loadScript).toHaveBeenCalledTimes(1);
    expect(loadScript.mock.calls[0][0]).toBe('./py/pyodide.js');
  });

  it('ensureScript 加载失败后重置缓存，下次可重试', async () => {
    const loader = loadPyodideLoader();
    const loadScript = vi.fn(() => Promise.reject(new Error('没有找到 pyodide.js')));

    const env = loader.createPythonRuntime({ loadScript });
    await expect(env.ensureScript()).rejects.toThrow('没有找到 pyodide.js');
    expect(env.runtime.scriptPromise).toBeNull();

    await expect(env.ensureScript()).rejects.toThrow('没有找到 pyodide.js');
    expect(loadScript).toHaveBeenCalledTimes(2);
  });

  it('已有 window.loadPyodide 时不再注入脚本', async () => {
    const loader = loadPyodideLoader();
    const loadScript = vi.fn(() => Promise.resolve());

    const env = loader.createPythonRuntime({ loadScript, loadPyodide: vi.fn() });
    await env.ensureScript();

    expect(loadScript).not.toHaveBeenCalled();
  });

  it('engine 脚本也加载不到时给出明确的错误', async () => {
    const loader = loadPyodideLoader();
    const log = vi.fn();

    const env = loader.createPythonRuntime({ loadScript: vi.fn(() => Promise.resolve()), log });
    await expect(env.ensure()).rejects.toThrow('Python 引擎没加载成功');
    expect(log).toHaveBeenCalledWith('⏳ 正在加载 Python 引擎（首次需要几秒）…');
  });

  it('并发调用共用同一次初始化，并且只调用一次 loadPyodide', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const loadPyodide = vi.fn(() => Promise.resolve(py));

    const env = loader.createPythonRuntime({ base: '../pyodide', loadPyodide });
    const first = env.ensure();
    const second = env.ensure();

    expect(first).toBe(second);

    await Promise.all([first, second]);
    expect(loadPyodide).toHaveBeenCalledTimes(1);
    expect(loadPyodide.mock.calls[0][0]).toEqual({ indexURL: '../pyodide/' });
    expect(env.runtime.loaded).toBe(py);
  });

  it('初始化完成后再次 ensure 不再重复加载', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const loadPyodide = vi.fn(() => Promise.resolve(py));

    const env = loader.createPythonRuntime({ loadPyodide });
    await env.ensure();
    const again = await env.ensure();

    expect(again).toBe(py);
    expect(loadPyodide).toHaveBeenCalledTimes(1);
  });

  it('初始化失败后重置 promise，允许重试', async () => {
    const loader = loadPyodideLoader();
    const loadPyodide = vi.fn(() => Promise.reject(new Error('引擎初始化失败')));

    const env = loader.createPythonRuntime({ loadPyodide });
    await expect(env.ensure()).rejects.toThrow('引擎初始化失败');
    expect(env.runtime.promise).toBeNull();

    await expect(env.ensure()).rejects.toThrow('引擎初始化失败');
    expect(loadPyodide).toHaveBeenCalledTimes(2);
  });

  it('初始化后按初始 packages 加载扩展库，并把进度交给 log', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const log = vi.fn();
    const loadPyodide = vi.fn(() => Promise.resolve(py));

    const env = loader.createPythonRuntime({
      packages: ['numpy', '', null],
      log,
      loadPyodide,
    });
    await env.ensure();

    expect(py.loadPackage).toHaveBeenCalledTimes(1);
    expect(py.loadPackage.mock.calls[0][0]).toEqual(['numpy']);

    py.loadPackage.mock.calls[0][1].messageCallback('Loading numpy');
    expect(log).toHaveBeenCalledWith('Loading numpy');
    expect(log).toHaveBeenCalledWith('✓ Python 3.12.0 就绪（完整语法 + 标准库）');
  });

  it('loadPackages 去重：已加载的库不会重复请求', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const loadPyodide = vi.fn(() => Promise.resolve(py));

    const env = loader.createPythonRuntime({ packages: ['numpy'], loadPyodide });
    await env.ensure();
    await env.loadPackages(['numpy', 'numpy']);
    expect(py.loadPackage).toHaveBeenCalledTimes(1);

    await env.loadPackages(['matplotlib']);
    expect(py.loadPackage).toHaveBeenCalledTimes(2);
    expect(py.loadPackage.mock.calls[1][0]).toEqual(['matplotlib']);
    expect(env.runtime.packages).toEqual(['numpy', 'matplotlib']);
  });

  it('stdout/stderr 按 UTF-8 字节流解码，stdin 使用注入的回调', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const outChunks = [];
    const errChunks = [];
    const loadPyodide = vi.fn(() => Promise.resolve(py));

    const env = loader.createPythonRuntime({
      loadPyodide,
      onStdout: (text) => outChunks.push(text),
      onStderr: (text) => errChunks.push(text),
      stdin: () => '42',
    });
    await env.ensure();

    const writeOut = py.streams.stdout.raw;
    const writeErr = py.streams.stderr.raw;
    const outBytes = Array.from(new TextEncoder().encode('你好'));
    const errBytes = Array.from(new TextEncoder().encode('出错'));

    // 逐字节喂入：半个中文字符不应被提前输出
    writeOut(outBytes[0]);
    writeOut(outBytes[1]);
    expect(outChunks.join('')).toBe('');
    writeOut(outBytes[2]);
    expect(outChunks.join('')).toBe('你');
    outBytes.slice(3).forEach((b) => writeOut(b));
    errBytes.forEach((b) => writeErr(b));

    expect(outChunks.join('')).toBe('你好');
    expect(errChunks.join('')).toBe('出错');
    expect(py.streams.stdin.stdin()).toBe('42');
  });

  it('没有提供 stdin 回调时不注册 setStdin', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();

    const env = loader.createPythonRuntime({ loadPyodide: vi.fn(() => Promise.resolve(py)) });
    await env.ensure();

    expect(py.streams.stdin).toBeNull();
    expect(py.streams.stdout).not.toBeNull();
  });

  it('站点把 .mjs 当非脚本返回时，改用 blob 引擎重试', async () => {
    const loader = loadPyodideLoader();
    const py = createFakePy();
    const engine = function fakeCreatePyodideModule() {};
    const log = vi.fn();
    const loadPyodide = vi
      .fn()
      .mockImplementationOnce(() =>
        Promise.reject(
          new Error(
            'Failed to fetch dynamically imported module: http://10.139.232.201/pyodide/pyodide.asm.mjs'
          )
        )
      )
      .mockImplementationOnce(() => Promise.resolve(py));
    const fetchText = vi.fn(() => Promise.resolve('export default function () {}'));
    const dynamicImport = vi.fn(() => Promise.resolve({ default: engine }));
    const createObjectUrl = vi.fn(() => 'blob:http://site/engine');
    const revokeObjectUrl = vi.fn();

    const env = loader.createPythonRuntime({
      loadPyodide,
      fetchText,
      dynamicImport,
      createObjectUrl,
      revokeObjectUrl,
      log,
    });
    await env.ensure();

    expect(loadPyodide).toHaveBeenCalledTimes(2);
    expect(loadPyodide.mock.calls[0][0]).toEqual({ indexURL: '../pyodide/' });
    expect(loadPyodide.mock.calls[1][0]).toEqual({
      indexURL: '../pyodide/',
      createPyodideModule: engine,
    });
    expect(fetchText.mock.calls[0][0]).toBe('../pyodide/pyodide.asm.mjs');
    expect(dynamicImport.mock.calls[0][0]).toBe('blob:http://site/engine');
    expect(revokeObjectUrl).toHaveBeenCalledWith('blob:http://site/engine');
    expect(env.runtime.loaded).toBe(py);
    expect(log).toHaveBeenCalledWith('⏳ 站点未把 .mjs 当作脚本返回，正在改用兼容方式加载引擎…');
  });

  it('不是模块加载类的错误不重试，直接抛出', async () => {
    const loader = loadPyodideLoader();
    const loadPyodide = vi.fn(() => Promise.reject(new Error('引擎初始化失败')));
    const fetchText = vi.fn(() => Promise.resolve(''));

    const env = loader.createPythonRuntime({ loadPyodide, fetchText });
    await expect(env.ensure()).rejects.toThrow('引擎初始化失败');
    expect(loadPyodide).toHaveBeenCalledTimes(1);
    expect(fetchText).not.toHaveBeenCalled();
  });

  it('兜底模块也取不到时给出可操作提示', async () => {
    const loader = loadPyodideLoader();
    const loadPyodide = vi.fn(() =>
      Promise.reject(new Error('Importing a module script failed.'))
    );
    const fetchText = vi.fn(() => Promise.reject(new Error('HTTP 404')));

    const env = loader.createPythonRuntime({ loadPyodide, fetchText });
    await expect(env.ensure()).rejects.toThrow('Python 引擎加载失败：HTTP 404');
    await expect(env.ensure()).rejects.toThrow('pyodide.asm.mjs 能正常访问');
  });
});

describe('FCPythonLoader.pyRunnerSrc', () => {
  it('默认用 _fc_code 作为运行变量，并带步数预算防死循环', () => {
    const loader = loadPyodideLoader();
    const src = loader.pyRunnerSrc();

    expect(src).toContain("exec(compile(_fc_code, '<程序>', 'exec'), globals())");
    expect(src).toContain('sys.settrace(_tracer)');
    expect(src).toContain('运行步数超限（疑似死循环），已自动停止');
  });

  it('可指定自定义变量名', () => {
    const loader = loadPyodideLoader();
    const src = loader.pyRunnerSrc('my_code');

    expect(src).toContain("exec(compile(my_code, '<程序>', 'exec'), globals())");
  });
});

describe('FCPythonLoader.pruneTrace', () => {
  it('只保留 <程序> 帧和最终错误，过滤 pyodide 内部调用栈', () => {
    const loader = loadPyodideLoader();
    const raw = [
      'Traceback (most recent call last):',
      '  File "/lib/python3.12/site-packages/_pyodide/_base.py", line 464, in eval_code_async',
      '    ...<12 lines>...',
      '  File "<exec>", line 2, in <module>',
      '  File "<程序>", line 3, in <module>',
      '    print(x)',
      '    ^^^^^^^^',
      'NameError: name \'x\' is not defined',
    ].join('\n');

    const result = loader.pruneTrace(raw);

    expect(result).toContain('File "<程序>", line 3');
    expect(result).toContain("NameError: name 'x' is not defined");
    expect(result).not.toContain('/lib/python');
    expect(result).not.toContain('_pyodide');
    expect(result).not.toContain('<exec>');
    expect(result).not.toContain('^^^^');
  });
});

describe('FCPythonLoader.cleanTrace', () => {
  it('把常见英文报错翻成中文提示', () => {
    const loader = loadPyodideLoader();

    expect(loader.cleanTrace('NameError: name \'x\' is not defined')).toBe(
      'NameError: 变量 x 还没定义（先给它赋值，或检查拼写）'
    );
    expect(loader.cleanTrace('SyntaxError: invalid syntax')).toBe('SyntaxError: 语法不对');
    expect(loader.cleanTrace('ZeroDivisionError: division by zero')).toBe(
      'ZeroDivisionError: 除数不能是 0'
    );
    expect(loader.cleanTrace('IndentationError: expected an indented block')).toBe(
      'IndentationError: 这里应该缩进（通常是在 if/while/for 的下一行）'
    );
  });

  it('识别中文符号并带出具体字符', () => {
    const loader = loadPyodideLoader();
    const msg = "SyntaxError: invalid character '＝' (U+FF1D)";

    expect(loader.cleanTrace(msg)).toBe(
      'SyntaxError: 有中文符号「＝」，请切换到英文输入法输入标点符号'
    );
  });

  it('空值安全返回空字符串', () => {
    const loader = loadPyodideLoader();

    expect(loader.cleanTrace(null)).toBe('');
    expect(loader.cleanTrace(undefined)).toBe('');
  });
});
