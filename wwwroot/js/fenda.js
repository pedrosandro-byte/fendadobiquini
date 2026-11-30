(function () {
            'use strict';

            var header      = document.getElementById('fbHeader');
            var menuBtn     = document.getElementById('fbMenuToggle');
            var menuClose   = document.getElementById('fbMenuClose');
            var drawer      = document.getElementById('fbDrawer');
            var overlay     = document.getElementById('fbOverlay');
            var searchBtn   = document.getElementById('fbSearchToggle');
            var searchPanel = document.getElementById('fbSearch');
            var searchInput = document.getElementById('fbSearchInput');
            var desktop     = window.matchMedia('(min-width: 1100px)');

            // O layout pode ser reutilizado em páginas com partes opcionais.
            if (!header || !menuBtn || !menuClose || !drawer || !overlay || !searchBtn || !searchPanel || !searchInput) return;

            /* Sombra do cabeçalho ao rolar a página */
            function aoRolar() {
                header.classList.toggle('is-scrolled', window.scrollY > 8);
            }
            window.addEventListener('scroll', aoRolar, { passive: true });
            aoRolar();

            /* Pesquisa */
            function pesquisaAberta() { return searchPanel.classList.contains('is-open'); }

            function abrirPesquisa() {
                searchPanel.classList.add('is-open');
                searchBtn.setAttribute('aria-expanded', 'true');
                searchInput.focus();
            }

            function fecharPesquisa(devolverFoco) {
                searchPanel.classList.remove('is-open');
                searchBtn.setAttribute('aria-expanded', 'false');
                if (devolverFoco) { searchBtn.focus(); }
            }

            searchBtn.addEventListener('click', function () {
                if (pesquisaAberta()) { fecharPesquisa(false); } else { abrirPesquisa(); }
            });

            /* Menu mobile (abrir / fechar) */
            function menuAberto() { return drawer.classList.contains('is-open'); }

            function abrirMenu() {
                fecharPesquisa(false);
                drawer.classList.add('is-open');
                drawer.setAttribute('aria-hidden', 'false');
                overlay.classList.add('is-open');
                overlay.setAttribute('aria-hidden', 'false');
                menuBtn.setAttribute('aria-expanded', 'true');
                document.body.classList.add('fb-lock');
                menuClose.focus();
            }

            function fecharMenu(devolverFoco) {
                drawer.classList.remove('is-open');
                drawer.setAttribute('aria-hidden', 'true');
                overlay.classList.remove('is-open');
                overlay.setAttribute('aria-hidden', 'true');
                menuBtn.setAttribute('aria-expanded', 'false');
                document.body.classList.remove('fb-lock');
                if (devolverFoco) { menuBtn.focus(); }
            }

            menuBtn.addEventListener('click', abrirMenu);
            menuClose.addEventListener('click', function () { fecharMenu(true); });
            overlay.addEventListener('click', function () { fecharMenu(true); });

            drawer.addEventListener('click', function (e) {
                var alvo = e.target;
                while (alvo && alvo !== drawer) {
                    if (alvo.tagName === 'A') { fecharMenu(false); return; }
                    alvo = alvo.parentNode;
                }
            });

            /* Teclado: ESC fecha; Tab fica preso dentro do menu aberto */
            document.addEventListener('keydown', function (e) {
                if (e.key === 'Escape' || e.key === 'Esc') {
                    if (menuAberto()) { fecharMenu(true); }
                    else if (pesquisaAberta()) { fecharPesquisa(true); }
                    return;
                }

                if (e.key === 'Tab' && menuAberto()) {
                    var itens = drawer.querySelectorAll('a[href], button:not([disabled])');
                    if (!itens.length) { return; }
                    var primeiro = itens[0];
                    var ultimo = itens[itens.length - 1];

                    if (e.shiftKey && document.activeElement === primeiro) {
                        e.preventDefault();
                        ultimo.focus();
                    } else if (!e.shiftKey && document.activeElement === ultimo) {
                        e.preventDefault();
                        primeiro.focus();
                    }
                }
            });

            /* Ao ampliar para o layout desktop, garante o menu mobile fechado */
            function aoMudarLargura(e) { if (e.matches && menuAberto()) { fecharMenu(false); } }
            if (desktop.addEventListener) { desktop.addEventListener('change', aoMudarLargura); }
            else if (desktop.addListener) { desktop.addListener(aoMudarLargura); }

            /* API pública: FendaDoBiquini.atualizarCarrinho(n) */
            window.FendaDoBiquini = window.FendaDoBiquini || {};
            window.FendaDoBiquini.atualizarCarrinho = function (qtd) {
                var n = parseInt(qtd, 10) || 0;
                var marcas = document.querySelectorAll('[data-fb-cart-count]');
                for (var i = 0; i < marcas.length; i++) {
                    marcas[i].textContent = n > 99 ? '99+' : String(n);
                    marcas[i].hidden = n <= 0;
                }
            };
        })();
