// Gestión de pasos (usa la constante `pasosReceta` inyectada desde la vista)
const stepText = document.getElementById('stepText');
const stepsList = document.getElementById('stepsList');
const btnAddStep = document.getElementById('btnAddStep');
const btnClearStep = document.getElementById('btnClearStep');
const currentStepNumber = document.getElementById('currentStepNumber');

// Inicializar steps a partir de pasosReceta (si viene desde el servidor)
let steps = [];
if (typeof pasosReceta !== 'undefined' && Array.isArray(pasosReceta)) {
    steps = pasosReceta.map(p => {
        // soportar distintas formas del objeto paso
        const texto = p.DescripcionPaso ?? p.Descripcion ?? p.Texto ?? p.texto ?? '';
        return { texto };
    });
}

let editingIndex = null;

function updateCurrentStepLabel() {
    if (!currentStepNumber || !btnAddStep) return;
    if (editingIndex !== null) {
        currentStepNumber.textContent = (editingIndex + 1);
        btnAddStep.textContent = 'Guardar cambios';
    } else {
        currentStepNumber.textContent = (steps.length + 1);
        btnAddStep.textContent = 'Añadir paso';
    }
}

function renderSteps() {
    if (!stepsList) return;
    stepsList.innerHTML = '';

    steps.forEach((step, index) => {
        const li = document.createElement('li');
        li.className = 'list-group-item d-flex justify-content-between align-items-start';
        li.dataset.index = index;

        li.innerHTML = `
            <div class="ms-2 me-auto">
                <div class="fw-semibold">Paso ${index + 1}</div>
                <p class="mb-0 step-text">${escapeHtml(step.texto)}</p>
                <input type="hidden" name="Pasos" value="${htmlAttributeEncode(step.texto)}">
            </div>
            <div class="btn-group btn-group-sm" role="group" aria-label="Acciones para el paso ${index + 1}">
                <button type="button" class="btn btn-outline-secondary btn-edit">Editar</button>
                <button type="button" class="btn btn-outline-danger btn-delete">Eliminar</button>
            </div>
        `;

        const btnEdit = li.querySelector('.btn-edit');
        const btnDelete = li.querySelector('.btn-delete');

        btnEdit.addEventListener('click', () => startEditStep(index));
        btnDelete.addEventListener('click', () => deleteStep(index));

        stepsList.appendChild(li);
    });

    updateCurrentStepLabel();
}

function addOrUpdateStep() {
    if (!stepText) return;
    const text = stepText.value.trim();
    if (!text) return;

    if (editingIndex !== null) {
        steps[editingIndex].texto = text;
        editingIndex = null;
    } else {
        steps.push({ texto: text });
    }

    stepText.value = '';
    renderSteps();
}

function startEditStep(index) {
    if (!stepText) return;
    editingIndex = index;
    stepText.value = steps[index].texto;
    stepText.focus();
    renderSteps();
}

function deleteStep(index) {
    steps.splice(index, 1);
    if (editingIndex === index) {
        editingIndex = null;
        if (stepText) stepText.value = '';
    } else if (editingIndex !== null && editingIndex > index) {
        // ajustar índice si se borró un paso anterior al que se estaba editando
        editingIndex = editingIndex - 1;
    }
    renderSteps();
}

// Helpers para evitar inyección en el HTML
function escapeHtml(str) {
    if (!str) return '';
    return str.replace(/[&<>"']/g, function (m) {
        return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[m];
    });
}
function htmlAttributeEncode(str) {
    return escapeHtml(String(str)).replace(/\n/g, '&#10;').replace(/\r/g, '&#13;');
}

// Event listeners
if (btnAddStep) btnAddStep.addEventListener('click', addOrUpdateStep);
if (btnClearStep) btnClearStep.addEventListener('click', () => {
    if (stepText) stepText.value = '';
    editingIndex = null;
    updateCurrentStepLabel();
});

// Initial render (mostrará los pasos que hayan llegado desde el servidor)
renderSteps();