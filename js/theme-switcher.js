/**
 * 主题切换器 - 支持原版和优化版样式切换
 * 使用 Cookie 持久化用户选择
 * 支持教师端设置全局主题
 */
(function(window) {
    'use strict';

    var ThemeSwitcher = {
        // 主题常量
        THEME_ORIGINAL: 'original',
        THEME_MODERN: 'modern',
        
        // Cookie 配置
        COOKIE_NAME: 'learnsite_theme',
        COOKIE_DOMAIN: '',
        COOKIE_PATH: '/',
        COOKIE_EXPIRES: 365,

        /**
         * 获取当前主题
         * @returns {string} 当前主题标识
         */
        getCurrentTheme: function() {
            // 优先从URL参数获取
            var urlParams = new URLSearchParams(window.location.search);
            var urlTheme = urlParams.get('theme');
            if (urlTheme && (urlTheme === this.THEME_ORIGINAL || urlTheme === this.THEME_MODERN)) {
                return urlTheme;
            }
            
            // 从Cookie获取
            var cookieValue = this.getCookie(this.COOKIE_NAME);
            if (cookieValue) {
                return cookieValue;
            }
            
            // 默认使用优化版主题
            return this.THEME_MODERN;
        },

        /**
         * 设置主题
         * @param {string} theme - 主题标识
         */
        setTheme: function(theme) {
            if (theme !== this.THEME_ORIGINAL && theme !== this.THEME_MODERN) {
                theme = this.THEME_MODERN;
            }
            
            // 设置 Cookie（持久化）
            this.setCookie(this.COOKIE_NAME, theme, this.COOKIE_EXPIRES);
            
            // 更新HTML标签属性
            document.documentElement.setAttribute('data-theme', theme);
            
            // 触发主题变更事件
            this.triggerThemeChange(theme);
        },

        /**
         * 切换主题
         */
        toggleTheme: function() {
            var currentTheme = this.getCurrentTheme();
            var newTheme = currentTheme === this.THEME_ORIGINAL ? this.THEME_MODERN : this.THEME_ORIGINAL;
            this.setTheme(newTheme);
            
            // 刷新页面以确保所有样式正确应用
            window.location.reload();
        },

        /**
         * 初始化主题
         */
        init: function() {
            var currentTheme = this.getCurrentTheme();
            
            // 在 HTML 标签上添加主题属性
            document.documentElement.setAttribute('data-theme', currentTheme);
            
            // 触发初始化事件
            this.triggerThemeChange(currentTheme);
            
            // 绑定切换按钮事件
            this.bindToggleButton();
        },

        /**
         * 绑定切换按钮事件
         */
        bindToggleButton: function() {
            var self = this;
            
            // 直接查找所有主题切换按钮
            var toggleButtons = document.querySelectorAll('[data-theme-toggle]');
            toggleButtons.forEach(function(button) {
                button.addEventListener('click', function(e) {
                    e.preventDefault();
                    self.toggleTheme();
                });
            });
            
            // 同时监听全局点击事件作为备份
            document.addEventListener('click', function(e) {
                var target = e.target;
                var toggleBtn = target.closest('[data-theme-toggle]');
                if (toggleBtn) {
                    e.preventDefault();
                    self.toggleTheme();
                }
            });
        },

        /**
         * 触发主题变更事件
         * @param {string} theme - 主题标识
         */
        triggerThemeChange: function(theme) {
            var event = new CustomEvent('themechange', {
                detail: {
                    theme: theme,
                    isModern: theme === this.THEME_MODERN
                }
            });
            document.dispatchEvent(event);
        },

        /**
         * 设置 Cookie
         */
        setCookie: function(name, value, days) {
            var expires = '';
            if (days) {
                var date = new Date();
                date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
                expires = '; expires=' + date.toUTCString();
            }
            var domain = this.COOKIE_DOMAIN ? '; domain=' + this.COOKIE_DOMAIN : '';
            document.cookie = name + '=' + (value || '') + expires + domain + '; path=' + this.COOKIE_PATH + '; SameSite=Lax';
        },

        /**
         * 获取 Cookie
         */
        getCookie: function(name) {
            var nameEQ = name + '=';
            var ca = document.cookie.split(';');
            for (var i = 0; i < ca.length; i++) {
                var c = ca[i];
                while (c.charAt(0) === ' ') c = c.substring(1, c.length);
                if (c.indexOf(nameEQ) === 0) return c.substring(nameEQ.length, c.length);
            }
            return null;
        },

        /**
         * 删除 Cookie
         */
        deleteCookie: function(name) {
            this.setCookie(name, '', -1);
        },

        /**
         * 设置全局主题（教师端使用）
         * @param {string} theme - 主题标识
         */
        setGlobalTheme: function(theme) {
            this.setTheme(theme);
            // 可以在这里添加服务器端保存逻辑
            console.log('Global theme set to:', theme);
        }
    };

    // 暴露全局对象
    window.ThemeSwitcher = ThemeSwitcher;

    // DOM 加载完成后初始化
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', function() {
            ThemeSwitcher.init();
        });
    } else {
        ThemeSwitcher.init();
    }

})(window);