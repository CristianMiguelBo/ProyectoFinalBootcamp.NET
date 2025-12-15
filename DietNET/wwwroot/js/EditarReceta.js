// === EditarReceta.js - inicializa pasos e ingredientes desde servidor ===

// Slider tiempo preparación
const tiempoInput = document.getElementById('tiempoPreparacion');
const tiempoValor = document.getElementById('tiempoValor');
if (tiempoInput && tiempoValor) {
    const updateTiempo = () => { tiempoValor.textContent = `${tiempoInput.value} min`; };
    updateTiempo();
    tiempoInput.addEventListener('input', updateTiempo);
}

// === Gestión de pasos ===
const stepText = document.getElementById('stepText');
const stepsList = document.getElementById('stepsList');
const btnAddStep = document.getElementById('btnAddStep');
const btnClearStep = document.getElementById('btnClearStep');
const currentStepNumber = document.getElementById('currentStepNumber');

let steps = [];
let editingIndex = null;

// Inicializar desde pasosReceta inyectado (si existe)
if (typeof pasosReceta !== 'undefined' && Array.isArray(pasosReceta)) {
    steps = pasosReceta.map(p => ({ texto: p.Texto ?? p.DescripcionPaso ?? '' }));
}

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
                <button type="button" class="btn btn-outline-secondary btn-edit shadow-none">Editar</button>
                <button type="button" class="btn btn-outline-danger btn-delete shadow-none">Eliminar</button>
            </div>
        `;
        li.querySelector('.btn-edit').addEventListener('click', () => startEditStep(index));
        li.querySelector('.btn-delete').addEventListener('click', () => deleteStep(index));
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
        editingIndex = editingIndex - 1;
    }
    renderSteps();
}

if (btnAddStep) btnAddStep.addEventListener('click', addOrUpdateStep);
if (btnClearStep) btnClearStep.addEventListener('click', () => {
    if (stepText) stepText.value = '';
    editingIndex = null;
    updateCurrentStepLabel();
});

// === Gestión de ingredientes ===
const ingredientSearch = document.getElementById("ingredientSearch");
const ingredientSuggestions = document.getElementById("ingredientSuggestions");
const clearIngredientSearch = document.getElementById("clearIngredientSearch");
const ingredientsListBody = document.getElementById("ingredientsList");

let selectedIngredients = [];

// Inicializar selectedIngredients desde recetaIngredientes (servida por la vista)
if (typeof recetaIngredientes !== 'undefined' && Array.isArray(recetaIngredientes) && recetaIngredientes.length > 0) {
    selectedIngredients = recetaIngredientes.map(ri => {
        const ing = Array.isArray(availableIngredients) ? availableIngredients.find(a => a.Id === ri.IngredienteId) : null;
        const uni = Array.isArray(availableUnits) ? availableUnits.find(u => u.Id === ri.UnidadId) : null;
        return {
            id: ri.IngredienteId,
            nombre: ing ? ing.Nombre : '',
            cantidad: ri.Cantidad ?? '',
            unidadId: ri.UnidadId ?? null
        };
    });
} else {
    selectedIngredients = [];
}

function renderSuggestions() {
    if (!ingredientSearch || !ingredientSuggestions) return;
    const term = ingredientSearch.value.trim().toLowerCase();
    ingredientSuggestions.innerHTML = "";
    if (!term) {
        ingredientSuggestions.classList.add("d-none");
        return;
    }
    const matches = (Array.isArray(availableIngredients) ? availableIngredients : []).filter(i =>
        i.Nombre.toLowerCase().includes(term)
    );
    if (matches.length === 0) {
        ingredientSuggestions.classList.add("d-none");
        return;
    }
    matches.forEach(ing => {
        const li = document.createElement("li");
        li.className = "list-group-item list-group-item-action";
        li.textContent = ing.Nombre;
        li.addEventListener("click", () => {
            addIngredient(ing);
            ingredientSearch.value = "";
            ingredientSuggestions.classList.add("d-none");
        });
        ingredientSuggestions.appendChild(li);
    });
    ingredientSuggestions.classList.remove("d-none");
}

function addIngredient(ingredientObj) {
    if (!ingredientObj) return;
    if (selectedIngredients.some(i => i.id === ingredientObj.Id)) return;
    selectedIngredients.push({
        id: ingredientObj.Id,
        nombre: ingredientObj.Nombre,
        cantidad: "",
        unidadId: null
    });
    renderIngredientsTable();
}

function renderIngredientsTable() {
    if (!ingredientsListBody) return;
    ingredientsListBody.innerHTML = "";
    selectedIngredients.forEach((ing, index) => {
        const tr = document.createElement("tr");

        const options = (Array.isArray(availableUnits) ? availableUnits : []).map(u =>
            `<option value="${u.Id}" ${ing.unidadId === u.Id ? "selected" : ""}>${escapeHtml(u.Nombre)}</option>`
        ).join("");

        tr.innerHTML = `
            <td>
                ${escapeHtml(ing.nombre)}
                <input type="hidden" name="Ingredietes" value="${ing.id}">
            </td>
            <td>
                <div class="input-group input-group-sm">
                    <input type="text" class="form-control cantidad shadow-none" name="Cantidades" value="${htmlAttributeEncode(ing.cantidad)}" placeholder="Cantidad" aria-label="Cantidad para ${escapeHtml(ing.nombre)}">
                    <select class="form-select shadow-none" name="Unidades" aria-label="Unidad para ${escapeHtml(ing.nombre)}">
                        <option value="" disabled ${ing.unidadId === null ? "selected" : ""}>Elige</option>
                        ${options}
                    </select>
                </div>
            </td>
            <td class="text-end">
                <button type="button" aria-label="Eliminar ingrediente" class="btn btn-outline-danger btn-sm remove-ing shadow-none">
                    <i class="bi bi-trash" aria-hidden="true"></i>
                </button>
            </td>
        `;

        // Listeners
        tr.querySelector(".remove-ing").addEventListener("click", () => {
            selectedIngredients.splice(index, 1);
            renderIngredientsTable();
        });

        const cantidadInput = tr.querySelector("input.cantidad");
        const unidadSelect = tr.querySelector("select");

        if (cantidadInput) {
            cantidadInput.addEventListener("input", e => {
                selectedIngredients[index].cantidad = e.target.value;
            });
        }
        if (unidadSelect) {
            unidadSelect.addEventListener("change", e => {
                selectedIngredients[index].unidadId = e.target.value ? parseInt(e.target.value) : null;
            });
        }

        ingredientsListBody.appendChild(tr);
    });
}

// Event hookups
if (ingredientSearch) ingredientSearch.addEventListener('input', renderSuggestions);
if (clearIngredientSearch && ingredientSearch && ingredientSuggestions) {
    clearIngredientSearch.addEventListener('click', () => {
        ingredientSearch.value = "";
        ingredientSuggestions.classList.add("d-none");
    });
}

// Helpers para seguridad en HTML
function escapeHtml(str) {
    if (str == null) return '';
    return String(str).replace(/[&<>"']/g, function (m) {
        return ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[m];
    });
}
function htmlAttributeEncode(str) {
    return escapeHtml(String(str ?? '')).replace(/\n/g, '&#10;').replace(/\r/g, '&#13;');
}

// Inicializar vistas
renderSteps();
renderIngredientsTable();