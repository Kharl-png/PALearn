(() => {
    const modal = document.getElementById('subject-modal');
    if (!modal) return;

    const search = document.getElementById('subject-search');
    const chips = document.getElementById('subject-chips');
    const emptyNote = document.getElementById('subject-empty');
    const noneNote = document.getElementById('subject-none');
    const countNote = document.getElementById('subject-count');
    const boxes = [...modal.querySelectorAll('input[type="checkbox"]')];
    const options = [...modal.querySelectorAll('.subject-option')];
    const groups = [...modal.querySelectorAll('.subject-group')];

    // Rebuild the chips from the checked boxes
    function renderChips() {
        chips.replaceChildren();
        const checked = boxes.filter(b => b.checked);

        checked.forEach(box => {
            const chip = document.createElement('span');
            chip.className = 'badge rounded-pill text-bg-light border text-dark fw-semibold d-inline-flex align-items-center';

            const label = document.createElement('span');
            label.textContent = box.dataset.label;

            const remove = document.createElement('button');
            remove.type = 'button';
            remove.className = 'btn-close ms-2';
            remove.style.fontSize = '.55rem';
            remove.setAttribute('aria-label', 'Remove ' + box.dataset.label);
            remove.addEventListener('click', () => { box.checked = false; renderChips(); });

            chip.append(label, remove);
            chips.append(chip);
        });

        emptyNote.classList.toggle('d-none', checked.length > 0);
        countNote.textContent = checked.length === 0 ? '' : checked.length + ' selected';
    }

    // Hide options that don't match, and hide groups with nothing left
    function filter() {
        const q = search.value.trim().toLowerCase();
        options.forEach(o => o.classList.toggle('d-none', q !== '' && !o.dataset.search.includes(q)));
        groups.forEach(g => g.classList.toggle('d-none', !g.querySelector('.subject-option:not(.d-none)')));
        noneNote.classList.toggle('d-none', groups.some(g => !g.classList.contains('d-none')));
    }

    boxes.forEach(b => b.addEventListener('change', renderChips));
    search.addEventListener('input', filter);

    // Enter in the search box must not submit the form
    search.addEventListener('keydown', e => { if (e.key === 'Enter') e.preventDefault(); });

    modal.addEventListener('shown.bs.modal', () => search.focus());
    modal.addEventListener('hidden.bs.modal', () => { search.value = ''; filter(); });

    renderChips();
})();