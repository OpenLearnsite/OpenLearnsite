/* ============================================================
 * textbook-examples.js —— 信息科技教材（湘科版六年级）配套示例
 *
 * 【数据说明】
 *   公开版曾把示例数据整体移除，导致「教材」入口是隐藏的（.tb-off）。
 *   这里按湘科版六年级上/下册的单元与活动结构，自建了一套示例程序，
 *   内容由项目组按教材知识点编写，老师使用时可对照教材逐条校对。
 *
 * 【为什么用 MicroPython 源码】
 *   app.js 的 loadTextbookExample() 会把这里的源码交给
 *   ZKB.Py2Blocks.parse() 反解成积木，学生打开就能看懂、能改，
 *   生成出来的代码也与教材示例一致，可以直接上传到掌控板。
 *   所以下面的源码只用 Py2Blocks 已支持的语法：
 *     def / button_a.event_pressed / while True / while not(...)
 *     if-else / for-in-range / 变量赋值
 *     oled.DispChar/oled.show/oled.fill
 *     rgb.fill/rgb.write
 *     time.sleep / time.sleep_ms
 *     light.read / sound.read / ultrasonic.distance
 *     dht11.temperature / dht11.humidity
 *     button_a.is_pressed / touchPad_P.is_pressed
 *     accelerometer.get_x / get_y / get_z
 *     p1.write_digital / p1.read_digital / p1.read_analog
 *     servo_0.write_angle / parrot.set_speed
 *     music.play / music.stop / print
 *   新增示例时请沿用这些写法，否则 Py2Blocks 会降级成「代码」而看不到积木。
 *
 * 【结构契约】（app.js renderTextbookMenu / loadTextbookExample 读取）
 *   ZKB.TEXTBOOK_GROUPS = [{ book, unit, items: [{ act, file, devices?, scene? }] }]
 *   ZKB.TEXTBOOK_PY(file) → 该示例的 MicroPython 源码字符串
 * ============================================================ */
(function (global) {
  'use strict';
  var ZKB = global.ZKB || (global.ZKB = {});

  /* ============================================================
   * 一、示例源码
   *   key = items[].file，值 = MicroPython 源码（UTF-8）
   * ============================================================ */
  var SRC = {

    /* ---------------- 上册 · 第一单元 认识掌控板 ---------------- */

    'g6a-1-1-rgb.py': [
      '# 活动1 点亮板载彩灯：红 → 绿 → 蓝',
      'rgb.fill((255, 0, 0))',
      'rgb.write()',
      'time.sleep(1)',
      'rgb.fill((0, 255, 0))',
      'rgb.write()',
      'time.sleep(1)',
      'rgb.fill((0, 0, 255))',
      'rgb.write()',
      'time.sleep(1)',
      'rgb.fill((0, 0, 0))',
      'rgb.write()'
    ].join('\n'),

    'g6a-1-2-button.py': [
      '# 活动2 按键 A 控制彩灯：按下变绿，屏幕给出提示',
      'def on_button_a_pressed(_):',
      '    rgb.fill((0, 255, 0))',
      '    rgb.write()',
      "    oled.DispChar(str('绿灯亮'), 0, 0, 1)",
      '    oled.show()',
      '    time.sleep(1)',
      '    rgb.fill((0, 0, 0))',
      '    rgb.write()',
      '',
      'button_a.event_pressed = on_button_a_pressed',
      '',
      'while True:',
      '    time.sleep_ms(200)'
    ].join('\n'),

    'g6a-1-3-oled.py': [
      '# 活动3 在 OLED 屏幕上显示两行文字',
      'oled.fill(0)',
      "oled.DispChar(str('信息科技'), 16, 0, 1)",
      "oled.DispChar(str('六年级'), 32, 16, 1)",
      'oled.show()'
    ].join('\n'),

    /* ---------------- 上册 · 第二单元 传感器探秘 ---------------- */

    'g6a-2-1-light.py': [
      '# 活动1 光线检测：太暗时彩灯变红',
      'while True:',
      '    v = light.read()',
      '    oled.fill(0)',
      "    oled.DispChar(str('光照'), 0, 0, 1)",
      '    oled.DispChar(str(v), 0, 16, 1)',
      '    oled.show()',
      '    if v < 300:',
      '        rgb.fill((255, 0, 0))',
      '    else:',
      '        rgb.fill((0, 255, 0))',
      '    rgb.write()',
      '    time.sleep(0.5)'
    ].join('\n'),

    'g6a-2-2-ultrasonic.py': [
      '# 活动2 超声波测距：距离小于 20 厘米时亮红灯',
      'while True:',
      '    d = ultrasonic.distance()',
      '    oled.fill(0)',
      "    oled.DispChar(str('距离'), 0, 0, 1)",
      '    oled.DispChar(str(d), 0, 16, 1)',
      '    oled.show()',
      '    if d < 20:',
      '        rgb.fill((255, 0, 0))',
      '    else:',
      '        rgb.fill((0, 0, 0))',
      '    rgb.write()',
      '    time.sleep(0.2)'
    ].join('\n'),

    'g6a-2-3-dht.py': [
      '# 活动3 温湿度采集：把温度和湿度显示在屏幕上',
      'while True:',
      '    t = dht11.temperature()',
      '    h = dht11.humidity()',
      '    oled.fill(0)',
      "    oled.DispChar(str('温度'), 0, 0, 1)",
      '    oled.DispChar(str(t), 0, 16, 1)',
      "    oled.DispChar(str('湿度'), 64, 0, 1)",
      '    oled.DispChar(str(h), 64, 16, 1)',
      '    oled.show()',
      '    time.sleep(1)'
    ].join('\n'),

    /* ---------------- 上册 · 第三单元 智能控制 ---------------- */

    'g6a-3-1-touch.py': [
      '# 活动1 触摸开关灯：按住触摸引脚 P 时点亮白光',
      'while True:',
      '    if touchPad_P.is_pressed():',
      '        rgb.fill((255, 255, 255))',
      '    else:',
      '        rgb.fill((0, 0, 0))',
      '    rgb.write()',
      '    time.sleep_ms(100)'
    ].join('\n'),

    'g6a-3-2-sound.py': [
      '# 活动2 声音控制：声音超过阈值时彩灯变青',
      'while True:',
      '    s = sound.read()',
      '    oled.fill(0)',
      "    oled.DispChar(str('声音'), 0, 0, 1)",
      '    oled.DispChar(str(s), 0, 16, 1)',
      '    oled.show()',
      '    if s > 600:',
      '        rgb.fill((0, 255, 255))',
      '    else:',
      '        rgb.fill((0, 0, 0))',
      '    rgb.write()',
      '    time.sleep(0.1)'
    ].join('\n'),

    'g6a-3-3-accel.py': [
      '# 活动3 加速度传感器：读取 X、Y 两个方向的值',
      'while True:',
      '    x = accelerometer.get_x()',
      '    y = accelerometer.get_y()',
      '    oled.fill(0)',
      "    oled.DispChar(str('X'), 0, 0, 1)",
      '    oled.DispChar(str(x), 0, 16, 1)',
      "    oled.DispChar(str('Y'), 64, 0, 1)",
      '    oled.DispChar(str(y), 64, 16, 1)',
      '    oled.show()',
      '    time.sleep(0.2)'
    ].join('\n'),

    /* ---------------- 下册 · 第四单元 智能小车 ---------------- */

    'g6b-1-1-straight.py': [
      '# 活动1 小车直行：两个电机同速前进',
      'while True:',
      '    parrot.set_speed(parrot.MOTOR_1, 60)',
      '    parrot.set_speed(parrot.MOTOR_2, 60)',
      '    time.sleep(2)'
    ].join('\n'),

    'g6b-1-2-turn.py': [
      '# 活动2 小车转弯：左右电机转速不同，车身就会转向',
      'def 左转():',
      '    parrot.set_speed(parrot.MOTOR_1, 30)',
      '    parrot.set_speed(parrot.MOTOR_2, 80)',
      '',
      'def 右转():',
      '    parrot.set_speed(parrot.MOTOR_1, 80)',
      '    parrot.set_speed(parrot.MOTOR_2, 30)',
      '',
      'while True:',
      '    左转()',
      '    time.sleep(1)',
      '    右转()',
      '    time.sleep(1)'
    ].join('\n'),

    'g6b-1-3-avoid.py': [
      '# 活动3 自动避障：前方有障碍就停车，否则继续前进',
      'def 前进():',
      '    parrot.set_speed(parrot.MOTOR_1, 60)',
      '    parrot.set_speed(parrot.MOTOR_2, 60)',
      '',
      'def 停车():',
      '    parrot.set_speed(parrot.MOTOR_1, 0)',
      '    parrot.set_speed(parrot.MOTOR_2, 0)',
      '',
      'while True:',
      '    if ultrasonic.distance() > 20:',
      '        前进()',
      '    else:',
      '        停车()',
      '    time.sleep(0.2)'
    ].join('\n'),

    /* ---------------- 下册 · 第五单元 创意作品 ---------------- */

    'g6b-2-1-card.py': [
      '# 活动1 声光贺卡：先播放生日歌，再让彩灯交替闪烁',
      'music.play(music.BIRTHDAY, wait=False, loop=False)',
      'while True:',
      '    rgb.fill((255, 0, 128))',
      '    rgb.write()',
      '    time.sleep(0.5)',
      '    rgb.fill((0, 128, 255))',
      '    rgb.write()',
      '    time.sleep(0.5)'
    ].join('\n'),

    'g6b-2-2-timer.py': [
      '# 活动2 时间提醒器：按下按键 A 就响铃并提示',
      'while True:',
      '    if button_a.is_pressed():',
      '        music.play(music.BA_DING, wait=True)',
      '        oled.fill(0)',
      "        oled.DispChar(str('时间到'), 16, 0, 1)",
      '        oled.show()',
      '    time.sleep_ms(100)'
    ].join('\n'),

    'g6b-2-3-music.py': [
      '# 活动3 音乐播放器：播放一段旋律，3 秒后停止',
      'music.play(music.ODE, wait=False, loop=False)',
      'time.sleep(3)',
      'music.stop()',
      "oled.DispChar(str('已停止'), 0, 0, 1)",
      'oled.show()'
    ].join('\n'),

    /* ---------------- 下册 · 第六单元 综合实践 ---------------- */

    'g6b-3-1-lamp.py': [
      '# 活动1 智能台灯：光线不足时自动开灯',
      'while True:',
      '    v = light.read()',
      '    oled.fill(0)',
      '    if v < 300:',
      '        p1.write_digital(1)',
      "        oled.DispChar(str('开灯'), 0, 0, 1)",
      '    else:',
      '        p1.write_digital(0)',
      "        oled.DispChar(str('关灯'), 0, 0, 1)",
      '    oled.show()',
      '    time.sleep(0.3)'
    ].join('\n'),

    'g6b-3-2-posture.py': [
      '# 活动2 坐姿提醒器：头部离桌面太近就响铃并亮红灯',
      'while True:',
      '    d = ultrasonic.distance()',
      '    if d < 10:',
      '        music.play(music.BA_DING, wait=False, loop=False)',
      '        rgb.fill((255, 0, 0))',
      '    else:',
      '        music.stop()',
      '        rgb.fill((0, 255, 0))',
      '    rgb.write()',
      '    time.sleep(0.5)'
    ].join('\n'),

    'g6b-3-3-fan.py': [
      '# 活动3 节能风扇：温度高时转得快，温度低时转得慢',
      'while True:',
      '    t = dht11.temperature()',
      '    if t > 28:',
      '        parrot.set_speed(parrot.MOTOR_1, 80)',
      '    else:',
      '        parrot.set_speed(parrot.MOTOR_1, 30)',
      '    time.sleep(0.5)'
    ].join('\n')
  };

  /* ============================================================
   * 二、目录（湘科版六年级上/下册）
   *   devices —— 载入时自动添加的拓展设备（键见 devices.js）
   *   scene   —— 载入后切换的舞台情景（键见 stage-scene.js SCENES）
   * ============================================================ */
  ZKB.TEXTBOOK_GROUPS = [
    {
      book: '六年级上册', unit: '第一单元 认识掌控板',
      items: [
        { act: '点亮板载彩灯', file: 'g6a-1-1-rgb.py', scene: 'smarthome' },
        { act: '按键控制彩灯', file: 'g6a-1-2-button.py', scene: 'smarthome' },
        { act: '屏幕显示文字', file: 'g6a-1-3-oled.py' }
      ]
    },
    {
      book: '六年级上册', unit: '第二单元 传感器探秘',
      items: [
        { act: '光线检测', file: 'g6a-2-1-light.py', scene: 'study' },
        { act: '超声波测距', file: 'g6a-2-2-ultrasonic.py', devices: ['ultrasonic'] },
        { act: '温湿度采集', file: 'g6a-2-3-dht.py', devices: ['dht'] }
      ]
    },
    {
      book: '六年级上册', unit: '第三单元 智能控制',
      items: [
        { act: '触摸开关灯', file: 'g6a-3-1-touch.py', scene: 'study' },
        { act: '声音控制彩灯', file: 'g6a-3-2-sound.py', devices: ['mic'], scene: 'smarthome' },
        { act: '加速度传感器', file: 'g6a-3-3-accel.py' }
      ]
    },
    {
      book: '六年级下册', unit: '第四单元 智能小车',
      items: [
        { act: '小车直行', file: 'g6b-1-1-straight.py', devices: ['car'] },
        { act: '小车转弯', file: 'g6b-1-2-turn.py', devices: ['car'] },
        { act: '自动避障', file: 'g6b-1-3-avoid.py', devices: ['car', 'ultrasonic'] }
      ]
    },
    {
      book: '六年级下册', unit: '第五单元 创意作品',
      items: [
        { act: '声光贺卡', file: 'g6b-2-1-card.py', scene: 'greetcard' },
        { act: '时间提醒器', file: 'g6b-2-2-timer.py', scene: 'study' },
        { act: '音乐播放器', file: 'g6b-2-3-music.py' }
      ]
    },
    {
      book: '六年级下册', unit: '第六单元 综合实践',
      items: [
        { act: '智能台灯', file: 'g6b-3-1-lamp.py', devices: ['ledModule'], scene: 'study' },
        { act: '坐姿提醒器', file: 'g6b-3-2-posture.py', devices: ['ultrasonic'], scene: 'posture' },
        { act: '节能风扇', file: 'g6b-3-3-fan.py', devices: ['dht', 'fan'], scene: 'energy' }
      ]
    }
  ];

  ZKB.TEXTBOOK_PY = function (file) {
    return Object.prototype.hasOwnProperty.call(SRC, String(file || '')) ? SRC[String(file)] : '';
  };

})(window);
