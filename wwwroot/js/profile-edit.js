// @ts-nocheck
(function () {
    // ----- skills -----
    var list = document.getElementById('skill-list');
    var input = document.getElementById('skill-input');
    var addBtn = document.getElementById('skill-add');
    var msg = document.getElementById('skill-msg');
    var MAX = 15, MAXLEN = 40;

    if (list && input && addBtn && msg) {
        var current = function () {
            return Array.prototype.map.call(
                list.querySelectorAll('input[name="Skills"]'),
                function (i) { return i.value.toLowerCase(); });
        };

        var addSkill = function () {
            var name = input.value.replace(/\s+/g, ' ').trim();
            msg.textContent = '';
            if (!name) return;
            if (name.length > MAXLEN) { msg.textContent = 'A skill can be at most ' + MAXLEN + ' characters.'; return; }
            if (current().indexOf(name.toLowerCase()) !== -1) { input.value = ''; return; }
            if (current().length >= MAX) { msg.textContent = 'You can list up to ' + MAX + ' skills.'; return; }

            var chip = document.createElement('span');
            chip.className = 'badge rounded-pill text-bg-light border text-dark fw-semibold skill-chip d-inline-flex align-items-center';
            var label = document.createElement('span');
            label.textContent = name;
            var hidden = document.createElement('input');
            hidden.type = 'hidden'; hidden.name = 'Skills'; hidden.value = name;
            var x = document.createElement('button');
            x.type = 'button'; x.className = 'btn-close ms-2'; x.style.fontSize = '.55rem';
            x.setAttribute('aria-label', 'Remove ' + name);
            chip.appendChild(label); chip.appendChild(hidden); chip.appendChild(x);
            list.appendChild(chip);
            input.value = '';
            input.focus();
        };

        addBtn.addEventListener('click', addSkill);
        input.addEventListener('keydown', function (e) {
            if (e.key === 'Enter') { e.preventDefault(); addSkill(); }
        });
        list.addEventListener('click', function (e) {
            var btn = e.target.closest('.btn-close');
            if (btn) btn.closest('.skill-chip').remove();
        });
    }

    // ----- available hours -----
    var slotList = document.getElementById('slot-list');
    var slotAdd = document.getElementById('slot-add');
    var tpl = document.getElementById('slot-template');

    if (slotList && slotAdd && tpl) {
        var next = parseInt(slotAdd.getAttribute('data-next'), 10) || 0;

        slotAdd.addEventListener('click', function () {
            var wrap = document.createElement('div');
            wrap.innerHTML = tpl.innerHTML.split('__i__').join('n' + (next++));
            slotList.appendChild(wrap.firstElementChild);
        });
        slotList.addEventListener('click', function (e) {
            var btn = e.target.closest('[data-remove-slot]');
            if (btn) btn.closest('.slot-row').remove();
        });
    }
})();