// Physical-key -> finger mapping (US QWERTY, standard touch-typing chart).
const FINGER_MAP = {
  '`': 'l-pinky', '1': 'l-pinky', 'q': 'l-pinky', 'a': 'l-pinky', 'z': 'l-pinky',
  '2': 'l-ring', 'w': 'l-ring', 's': 'l-ring', 'x': 'l-ring',
  '3': 'l-middle', 'e': 'l-middle', 'd': 'l-middle', 'c': 'l-middle',
  '4': 'l-index', 'r': 'l-index', 'f': 'l-index', 'v': 'l-index',
  '5': 'l-index', 't': 'l-index', 'g': 'l-index', 'b': 'l-index',
  '6': 'r-index', 'y': 'r-index', 'h': 'r-index', 'n': 'r-index',
  '7': 'r-index', 'u': 'r-index', 'j': 'r-index', 'm': 'r-index',
  '8': 'r-middle', 'i': 'r-middle', 'k': 'r-middle', ',': 'r-middle',
  '9': 'r-ring', 'o': 'r-ring', 'l': 'r-ring', '.': 'r-ring',
  '0': 'r-pinky', 'p': 'r-pinky', ';': 'r-pinky', '/': 'r-pinky',
  '-': 'r-pinky', "'": 'r-pinky', '[': 'r-pinky', ']': 'r-pinky',
  '!': 'l-pinky', '?': 'r-pinky', ':': 'r-pinky', '"': 'r-pinky', '(': 'r-ring', ')': 'r-pinky',
  ' ': 'thumb'
};

const FINGER_LABELS = {
  'l-pinky': '左手小指', 'l-ring': '左手无名指', 'l-middle': '左手中指',
  'l-index': '左手食指', 'r-index': '右手食指', 'r-middle': '右手中指',
  'r-ring': '右手无名指', 'r-pinky': '右手小指', 'thumb': '双手拇指（空格）'
};

// Visual keyboard layout, top to bottom. Shift is drawn but not a typed key.
const KEYBOARD_ROWS = [
  ['1', '2', '3', '4', '5', '6', '7', '8', '9', '0'],
  ['q', 'w', 'e', 'r', 't', 'y', 'u', 'i', 'o', 'p'],
  ['a', 's', 'd', 'f', 'g', 'h', 'j', 'k', 'l', ';'],
  ['z', 'x', 'c', 'v', 'b', 'n', 'm', ',', '.', '/']
];

// Each finger's resting position — where it sits on home row when not
// reaching for something else. Used to place the animated hand graphic.
const FINGER_HOME_KEY = {
  'l-pinky': 'a', 'l-ring': 's', 'l-middle': 'd', 'l-index': 'f',
  'r-index': 'j', 'r-middle': 'k', 'r-ring': 'l', 'r-pinky': ';',
  'thumb': ' '
};
