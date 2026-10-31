/*!
 * 流程图小画板的 Python 示例库 + 顶部「示例」下拉绑定
 * 浏览器里挂到 window.FCPythonExamples；单元测试可直接按文件加载。
 * 示例内容与 fix/liu/liuchentu2.html 保持一致。
 */
(function (global, factory) {
  var api = factory();
  global.FCPythonExamples = api;
  if (typeof module !== 'undefined' && module && module.exports) module.exports = api;
})(typeof window !== 'undefined' ? window : globalThis, function () {
  'use strict';

  var EXAMPLES = {
    sum: 'i = 0\nsum = 0\nwhile i < 5:\n    i = i + 1\n    sum = sum + i\nprint(sum)',
    odd: 'n = int(input())\nif n % 2 == 0:\n    print(\'偶数\')\nelse:\n    print(\'奇数\')',
    gcd: 'a = 48\nb = 36\nwhile a != b:\n    if a > b:\n        a = a - b\n    else:\n        b = b - a\nprint(a)',
    prime: 'n = 17\nis_prime = 1\nfor i in range(2, n):\n    if n % i == 0:\n        is_prime = 0\nif is_prime == 1:\n    print(f\'{n} 是质数\')\nelse:\n    print(f\'{n} 不是质数\')',
    table: 'for i in range(1, 10):\n    for j in range(1, i + 1):\n        print(f\'{j}×{i}={i * j}\')',
    fib: 'import math\n\ndef fib(n):\n    a, b = 0, 1\n    for _ in range(n):\n        a, b = b, a + b\n    return a\n\nfor i in range(1, 11):\n    print(f\'fib({i}) = {fib(i)}\')\nprint(\'黄金分割 ≈\', fib(20) / fib(19))',
    sort: 'nums = [5, 2, 8, 1, 9, 3]\nn = len(nums)\nfor i in range(n - 1):\n    for j in range(n - 1 - i):\n        if nums[j] > nums[j + 1]:\n            temp = nums[j]\n            nums[j] = nums[j + 1]\n            nums[j + 1] = temp\nprint(\'排序结果：\', nums)'
  };

  /**
   * 绑定顶部「示例」下拉：
   * 选中后把对应示例代码交给 loadCode(code, key)，并把下拉复位成「📖 示例…」，
   * 空选项和未知 key 直接忽略。
   */
  function bindExampleSelect(select, loadCode, examples) {
    if (!select) return null;
    var list = examples || EXAMPLES;
    var handler = function () {
      var key = select.value;
      select.value = '';
      if (!key) return;
      var code = list[key];
      if (!code) return;
      if (typeof loadCode === 'function') loadCode(code, key);
    };
    select.onchange = handler;
    return handler;
  }

  return { EXAMPLES: EXAMPLES, bindExampleSelect: bindExampleSelect };
});
