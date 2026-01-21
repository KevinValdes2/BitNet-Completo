/*!
 * FabMenu – Menú flotante tipo FAB con ancho uniforme, medición offscreen y estado vacío.
 *
 * Opciones:
 *   - loaderIcon        : HTML (ej: '<i class="fas fa-bell"></i>')
 *   - loaderText        : Texto del loader (ej: 'ANDON')
 *   - loaderDisplay     : { background:'#d9534f', color:'#fff' }
 *   - emptyStateText    : Texto si no hay items (default 'SIN ELEMENTOS')
 *   - emptyStateDisplay : Estilos del estado vacío (default gris)
 *   - onToggle(isOpen)  : Callback al abrir/cerrar
 *   - autoUniformWidth  : true/false – aplica uniformado automático (default: true)
 */
(function (global) {
  'use strict';

  function setContent(el, icon, text, fallback) {
    while (el.firstChild) el.removeChild(el.firstChild);

    if (icon && text) {
      var iconWrap = document.createElement('span');
      iconWrap.className = 'fab-ico';
      iconWrap.innerHTML = String(icon);

      var textWrap = document.createElement('span');
      textWrap.className = 'fab-txt';
      textWrap.textContent = String(text);

      el.appendChild(iconWrap);
      el.appendChild(textWrap);
      return;
    }
    if (icon) { el.innerHTML = String(icon); return; }
    if (text) {
      var textWrap2 = document.createElement('span');
      textWrap2.className = 'fab-txt';
      textWrap2.textContent = String(text);
      el.appendChild(textWrap2);
      return;
    }
    el.textContent = fallback || '';
  }

  function applyInlineStyles(el, styles) {
    if (!styles) return;
    for (var key in styles) {
      if (!Object.prototype.hasOwnProperty.call(styles, key)) continue;
      try { el.style[key] = styles[key]; } catch (e) { /* no-op */ }
    }
  }

  function throttle(fn, wait) {
    var t = null;
    return function () {
      if (t) return;
      var ctx = this, args = arguments;
      t = setTimeout(function () {
        t = null;
        fn.apply(ctx, args);
      }, wait);
    };
  }

  function FabMenu(items, options) {
    if (!(this instanceof FabMenu)) return new FabMenu(items, options);
    items = Array.isArray(items) ? items.slice() : [];
    options = options || {};

    var body = document.getElementsByTagName('body')[0];

    // ===== Estado vacío integrado =====
    var isEmpty = !items.length;
    if (isEmpty) {
      items = [{
        text: options.emptyStateText || 'SIN ELEMENTOS',
        display: options.emptyStateDisplay || { background:'#999', color:'#fff' },
        disabled: true,
        callback: function(){}
      }];
    }

    // Contenedor principal
    var wrapper = document.createElement('div');
    wrapper.className = 'fab-wrapper';

    // Construir items (de atrás hacia adelante para que queden arriba del loader)
    var builtItems = [];
    for (var i = items.length - 1; i >= 0; i--) {
      var cfg = items[i] || {};
      var item = document.createElement('button');
      item.type = 'button';
      item.className = 'fab-item';

      if (cfg.disabled) item.disabled = true;

      setContent(item, cfg.icon, cfg.text, '');
      if (typeof cfg.callback === 'function' && !cfg.disabled) {
        item.addEventListener('click', cfg.callback, false);
      }
      applyInlineStyles(item, cfg.display);

      wrapper.appendChild(item);
      builtItems.push(item);
    }

    // Botón loader/toggle
    var toggle = document.createElement('button');
    toggle.type = 'button';
    toggle.className = 'fab-toggle';
    setContent(toggle, options.loaderIcon, options.loaderText, '\u2261'); // ≡
    applyInlineStyles(toggle, options.loaderDisplay);
    wrapper.appendChild(toggle);

    // Inyección al DOM
    body.appendChild(wrapper);

    // Toggle por click (móvil/permantente)
    toggle.addEventListener('click', function (ev) {
      ev.stopPropagation();
      wrapper.classList.toggle('open');
      if (!wrapper.classList.contains('open')) {
        wrapper.classList.remove('hovering');
      }
      if (typeof options.onToggle === 'function') {
        options.onToggle(wrapper.classList.contains('open'));
      }
    }, false);

    // Hover “latch” (fallback si el CSS usa :has)
    var hoverTimer = null;
    function holdHover() {
      if (hoverTimer) { clearTimeout(hoverTimer); hoverTimer = null; }
      wrapper.classList.add('hovering');
    }
// Helper sin :has(): revisa si toggle o algún item está en :hover
function anySubHover(toggleEl, itemsArr) {
  if (toggleEl && toggleEl.matches && toggleEl.matches(':hover')) return true;
  for (var i = 0; i < itemsArr.length; i++) {
    var it = itemsArr[i];
    if (it && it.matches && it.matches(':hover')) return true;
  }
  return false;
}

function releaseHoverSoon() {
  if (hoverTimer) { clearTimeout(hoverTimer); }
  hoverTimer = setTimeout(function () {
    var stillHover = anySubHover(toggle, builtItems);
    if (!stillHover) wrapper.classList.remove('hovering');
  }, 60);
}

    toggle.addEventListener('mouseenter', holdHover, false);
    toggle.addEventListener('mouseleave', releaseHoverSoon, false);
    for (var j = 0; j < builtItems.length; j++) {
      builtItems[j].addEventListener('mouseenter', holdHover, false);
      builtItems[j].addEventListener('mouseleave', releaseHoverSoon, false);
    }

    // Cerrar al hacer click fuera
    document.addEventListener('click', function (ev) {
      if (!wrapper.contains(ev.target)) {
        wrapper.classList.remove('open');
        wrapper.classList.remove('hovering');
      }
    }, false);

    // ===== Uniformar ancho mediante CLON OFFSCREEN (sin tocar visibilidad del real) =====
    var self = this;

    function uniformarFabWidth(done) {
      var root = wrapper;
      if (!root) { if (typeof done==='function') done(); return; }

      // Clonar
      var ghost = root.cloneNode(true);
      ghost.classList.add('open');                 // abrir para medir items
      ghost.style.position = 'fixed';
      ghost.style.left = '-99999px';
      ghost.style.bottom = '0';
      ghost.style.pointerEvents = 'none';
      ghost.style.opacity = '0';                   // por si acaso
      ghost.style.maxWidth = 'none';

      // Resetear widths en el clon
      var gbtns = ghost.querySelectorAll('.fab-item, .fab-toggle');
      for (var i = 0; i < gbtns.length; i++) {
        gbtns[i].style.width = 'auto';
      }

      // Agregar, medir, quitar
      document.body.appendChild(ghost);
      requestAnimationFrame(function () {
        var max = 0;
        for (var k = 0; k < gbtns.length; k++) {
          var w = gbtns[k].getBoundingClientRect().width;
          if (w > max) max = w;
        }
        document.body.removeChild(ghost);

        // Aplicar al real
        var btns = root.querySelectorAll('.fab-item, .fab-toggle');
        var px = Math.ceil(max) + 'px';
        for (var m = 0; m < btns.length; m++) {
          btns[m].style.width = px;
        }

        if (typeof done === 'function') done();
      });
    }

    // Exponer API pública
    this.root = wrapper;
    this.isEmpty = isEmpty;
    this.open = function () { wrapper.classList.add('open'); };
    this.close = function () { wrapper.classList.remove('open'); };
    this.uniformWidth = function (cb) { uniformarFabWidth(cb); };
    this.destroy = function () {
      if (this._onResize) window.removeEventListener('resize', this._onResize);
      document.removeEventListener('click', this._docClickHandler || function(){});
      if (wrapper && wrapper.parentNode) wrapper.parentNode.removeChild(wrapper);
    };

    // Ejecutar uniformado inicial y escuchar resize si procede
    if (options.autoUniformWidth !== false) {
      uniformarFabWidth();
      this._onResize = throttle(function(){ uniformarFabWidth(); }, 100);
      window.addEventListener('resize', this._onResize);
    }
  }

  // Exponer en window
  global.FabMenu = FabMenu;
})(this);
