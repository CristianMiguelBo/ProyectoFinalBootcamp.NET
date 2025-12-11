// === Slider tiempo preparación ===
    const tiempoInput = document.getElementById('tiempoPreparacion');
    const tiempoValor = document.getElementById('tiempoValor');

    if (tiempoInput && tiempoValor) {
    const updateTiempo = () => {
        tiempoValor.textContent = `${tiempoInput.value} min`;
    };
    updateTiempo();
    tiempoInput.addEventListener('input', updateTiempo);
}

    // === Gestión de pasos ===
    const stepText = document.getElementById('stepText');
    const stepsList = document.getElementById('stepsList');
    const btnAddStep = document.getElementById('btnAddStep');
    const btnClearStep = document.getElementById('btnClearStep');
    const currentStepNumber = document.getElementById('currentStepNumber');
    // const hiddenPasos = document.getElementById('PasosJson'); // para enviar al servidor si quieres

    let steps = [];         // {texto: string }
    let editingIndex = null;

    function renderSteps() {
        stepsList.innerHTML = '';

    steps.forEach((step, index) => {
        const li = document.createElement('li');
    li.className = 'list-group-item d-flex justify-content-between align-items-start';
    li.dataset.index = index;

    li.innerHTML = `
    <div class="ms-2 me-auto">
        <div class="fw-semibold">Paso ${index + 1}</div>
        <p class="mb-0 step-text">${step.texto}</p>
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

    // hiddenPasos.value = JSON.stringify(steps); // C#: para enviarlo en el form
    updateCurrentStepLabel();
}

    function updateCurrentStepLabel() {
    if (editingIndex !== null) {
        currentStepNumber.textContent = (editingIndex + 1);
    btnAddStep.textContent = 'Guardar cambios';
    } else {
        currentStepNumber.textContent = (steps.length + 1);
    btnAddStep.textContent = 'Añadir paso';
    }
}

    function addOrUpdateStep() {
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
        editingIndex = index;
    stepText.value = steps[index].texto;
    stepText.focus();
    renderSteps();
}

    function deleteStep(index) {
        steps.splice(index, 1);
    if (editingIndex === index) {
        editingIndex = null;
    stepText.value = '';
    }
    renderSteps();
}

    if (btnAddStep) {
        btnAddStep.addEventListener('click', addOrUpdateStep);
}

    if (btnClearStep) {
        btnClearStep.addEventListener('click', () => {
            stepText.value = '';
            editingIndex = null;
            updateCurrentStepLabel();
        });
}

    // Inicializar pasos
    renderSteps();

    /* =======================
    // INGREDIENTES + UNIDADES
    // ======================= */

    // ⚠️ Aquí ya tienes los datos del servidor en tu vista Razor:
    // const availableIngredients = @Html.Raw(System.Text.Json.JsonSerializer.Serialize(Model.ListaIngredientes));

    //const availableUnits = [
    //{id: 1, nombre: "g" },
    //{id: 2, nombre: "kg" },
    //{id: 3, nombre: "ml" },
    //{id: 4, nombre: "l" },
    //{id: 5, nombre: "ud" }
//];

console.log(availableUnits);

    let selectedIngredients = [];

    const ingredientSearch = document.getElementById("ingredientSearch");
    const ingredientSuggestions = document.getElementById("ingredientSuggestions");
    const clearIngredientSearch = document.getElementById("clearIngredientSearch");
    const ingredientsListBody = document.getElementById("ingredientsList");

    function renderSuggestions() {
    if (!ingredientSearch || !ingredientSuggestions) return;

    const term = ingredientSearch.value.trim().toLowerCase();
    ingredientSuggestions.innerHTML = "";

    if (!term) {
        ingredientSuggestions.classList.add("d-none");
    return;
    }

    const matches = availableIngredients.filter(i =>
    i.NombreIngredientes.toLowerCase().includes(term)
    );

    if (matches.length === 0) {
        ingredientSuggestions.classList.add("d-none");
    return;
    }

    matches.forEach(ing => {
        const li = document.createElement("li");
    li.className = "list-group-item list-group-item-action";
    li.textContent = ing.NombreIngredientes;

        li.addEventListener("click", () => {
        addIngredient(ing);
    ingredientSearch.value = "";
    ingredientSuggestions.classList.add("d-none");
        });

    ingredientSuggestions.appendChild(li);
    });

    ingredientSuggestions.classList.remove("d-none");
}

    function addIngredient(ingredient) {
    if (selectedIngredients.some(i => i.id === ingredient.IdIngredientes)) return;

    selectedIngredients.push({
        id: ingredient.IdIngredientes,
    nombre: ingredient.NombreIngredientes,
    cantidad: "",
    unidadId: null
    });

    renderIngredientsTable();
}

    function renderIngredientsTable() {
        if (!ingredientsListBody) return;

        // Guardar valores actuales antes de borrar
        const rows = ingredientsListBody.querySelectorAll("tr");
        rows.forEach((row, index) => {
            console.log("==row==");
            console.log(row);
            console.log("==index==");
            console.log(index);
            const input = row.querySelector("input.cantidad");
            const select = row.querySelector("select");
            if (input) {
                console.log("Input")

                console.log(input)
                console.log(input.value)
                console.log(selectedIngredients[index].cantidad)

                selectedIngredients[index].cantidad = input.value;

            }

            if (select) {
                console.log("SELECT")
                console.log(select)
                console.log(select.value)
                console.log(selectedIngredients[index].cantidad)

                selectedIngredients[index].unidadId = select.value ? parseInt(select.value) : null;
            }
        });

    ingredientsListBody.innerHTML = "";

    selectedIngredients.forEach((ing, index) => {
        const tr = document.createElement("tr");

        const options = availableUnits.map(u =>
            `<option value="${u.IdUnidad}" ${ing.unidadId === u.IdUnidad ? "selected" : ""}>
      ${u.DiminutivoUnidad}
   </option>`
        ).join("");



    tr.innerHTML = `
    <td>
        ${ing.nombre}
        <input type="hidden" name="Ingredietes" value="${ing.id}">
    </td>
    <td>
        <div class="input-group input-group-sm">
            <input type="text"
                class="form-control cantidad"
                name="Cantidades"
                value="${ing.cantidad}"
                placeholder="Cantidad">
                <select class="form-select"
                    name="Unidades">
                    <option value="" disabled selected>Elige</option>
                    ${options}
                </select>
        </div>
    </td>
    <td class="text-end">
        <button type="button" class="btn btn-outline-danger btn-sm remove-ing">
            <i class="bi bi-trash"></i>
        </button>
    </td>
    `;

        tr.querySelector(".remove-ing").addEventListener("click", () => {
        selectedIngredients.splice(index, 1);
    renderIngredientsTable();
        });

        tr.querySelector("input").addEventListener("input", e => {
        ing.cantidad = e.target.value;
        });

        tr.querySelector("select").addEventListener("change", e => {
        ing.unidadId = e.target.value ? parseInt(e.target.value) : null;
        });

    ingredientsListBody.appendChild(tr);
    });
}

    if (ingredientSearch) {
        ingredientSearch.addEventListener("input", renderSuggestions);
}

    if (clearIngredientSearch && ingredientSearch && ingredientSuggestions) {
        clearIngredientSearch.addEventListener("click", () => {
            ingredientSearch.value = "";
            ingredientSuggestions.classList.add("d-none");
        });
}

    // inicializar tabla de ingredientes (por si hay datos del servidor)
    renderIngredientsTable();
