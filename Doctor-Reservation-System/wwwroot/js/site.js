(function () {
  'use strict';

  document.addEventListener('DOMContentLoaded', function () {
    var nav = document.querySelector('.navbar-tabibi');
    if (!nav || !window.addEventListener) return;

    var onScroll = function () {
      nav.classList.toggle('navbar-scrolled', window.scrollY > 6);
    };


    onScroll();
    window.addEventListener('scroll', onScroll, { passive: true });

    // Password Visibility Toggle
    document.addEventListener('click', function (e) {
      if (e.target.closest('[data-password-toggle]')) {
        const btn = e.target.closest('[data-password-toggle]');
        const targetSelector = btn.getAttribute('data-password-toggle');
        const input = document.querySelector(targetSelector);
        const icon = btn.querySelector('i');

        if (input && icon) {
          if (input.type === 'password') {
            input.type = 'text';
            icon.classList.remove('bi-eye');
            icon.classList.add('bi-eye-slash');
          } else {
            input.type = 'password';
            icon.classList.remove('bi-eye-slash');
            icon.classList.add('bi-eye');
          }
        }
      }
    });

  });
})();
