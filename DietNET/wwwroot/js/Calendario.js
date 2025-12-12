//const days = [    "Lunes",    "Martes",    "Miércoles",    "Jueves",    "Viernes",    "Sábado",    "Domingo"];

//const meals = ["Desayuno", "Almuerzo", "Cena", "Snack"];

// =======================
// Ejemplo de datos de favoritas (FRONT DEMO)
// En el futuro, esto vendrá de C# (Model) y se puede
// serializar a JS con un <script>.
// =======================

//const favoriteRecipes = [
//    {
//        id: 1,
//        titulo: "Postre 1",
//        descripcion: "Postre 1 riquísimo blablabla"
//    },
//    {
//        id: 2,
//        titulo: "Plato 1",
//        descripcion: "Plato 1 riquísimo blablabla"
//    },
//    {
//        id: 3,
//        titulo: "Ensalada fresca",
//        descripcion: "Ensalada ligera con verduras"
//    },
//    {
//        id: 4,
//        titulo: "Tortilla",
//        descripcion: "Clásica tortilla de patatas"
//    }
//    // C#: aquí se rellenaría con las favoritas reales del usuario
//];

//const plannerGrid = document.getElementById("plannerGrid");


// =======================
// Construcción del calendario
// =======================

//days.forEach(dayName => {
//    // Crear columna
//    const dayCol = document.createElement("section");
//    dayCol.className = "day-column";

//    dayCol.innerHTML = `
//        <header class="day-column__header">${dayName}</header>
//        <div class="day-column__body"></div>
//    `;

//    const body = dayCol.querySelector(".day-column__body");

//    // Crear los slots de comidas
//    meals.forEach(mealName => {
//        const slot = document.createElement("div");
//        slot.className = "meal-slot";
//        // guardamos día y comida en data-*
//        slot.dataset.day = dayName;
//        slot.dataset.meal = mealName;

//        slot.innerHTML = `
//            <button class="meal-chip" type="button">${mealName}</button>
//            <button class="meal-add" type="button"
//                    aria-label="Añadir receta a ${mealName} ${dayName}">
//                <i class="bi bi-plus"></i>
//            </button>
//        `;
//        body.appendChild(slot);

//        const addBtn = slot.querySelector(".meal-add");
//        addBtn.addEventListener("click", () => {
//            openFavoritesModal(dayName, mealName, slot);
//        });
//    });

//    plannerGrid.appendChild(dayCol);
//});

//const addBtn = document.getElementsByClassName("meal-add");
//addBtn.addEventListener("click", () => {
//    openFavoritesModal();
//});

//function openFavoritesModal() {
//    console.log("helooo");
//}

//// =======================
//// Modal: abrir / cerrar / pintar favoritas
//// =======================

//const favoritesModal = document.getElementById("favoritesModal");
//const favoritesGrid = document.getElementById("favoritesGrid");
//const modalMealSpan = document.getElementById("modalMeal");
//const modalDaySpan = document.getElementById("modalDay");
//const modalCloseBtn = document.querySelector(".calendar-modal__close");
//const modalBackdrop = document.querySelector(".calendar-modal__backdrop");

//let currentSlot = null; // slot (Desayuno/Lunes...) donde añadiremos la receta

//function openFavoritesModal(dayName, mealName, slotElement) {
//    currentSlot = slotElement;
//    modalDaySpan.textContent = dayName;
//    modalMealSpan.textContent = mealName;

//    renderFavoriteRecipes();

//    favoritesModal.classList.remove("d-none");
//    document.body.style.overflow = "hidden";
//}

//function closeFavoritesModal() {
//    favoritesModal.classList.add("d-none");
//    document.body.style.overflow = "";
//}

//// cerrar con X
//modalCloseBtn.addEventListener("click", closeFavoritesModal);

//// cerrar al pulsar en el fondo oscuro
//modalBackdrop.addEventListener("click", closeFavoritesModal);

//// Rellenar el grid del modal con las favoritas
//function renderFavoriteRecipes() {
//    favoritesGrid.innerHTML = "";

//    favoriteRecipes.forEach(receta => {
//        const card = document.createElement("button");
//        card.type = "button";
//        card.className = "modal-recipe-card";

//        card.innerHTML = `
//            <div class="modal-recipe-card__thumb"><!-- imagen en el futuro --></div>
//            <div class="modal-recipe-card__title">${receta.titulo}</div>
//            <div class="modal-recipe-card__desc">${receta.descripcion}</div>
//        `;

//        card.addEventListener("click", () => {
//            if (currentSlot) {
//                addRecipeToSlot(currentSlot, receta);
//            }
//            closeFavoritesModal();
//        });

//        favoritesGrid.appendChild(card);
//    });
//}


//// =======================
//// Añadir receta debajo del slot seleccionado
//// =======================

//function addRecipeToSlot(slot, receta) {
//    const dayBody = slot.parentElement; // .day-column__body

//    const recipeCard = document.createElement("div");
//    recipeCard.className = "recipe-card";

//    recipeCard.innerHTML = `
//        <button class="recipe-card__main" type="button">

//            <div class="recipe-thumb"></div>

//            <div class="recipe-info">

//                <div class="recipe-title">${receta.titulo}</div>
//                <div class="recipe-meta">${receta.descripcion}</div>

//            </div>

//        </button>

//        <button class="recipe-remove" type="button" aria-label="Eliminar receta"><i class="bi bi-x"></i></button>
//    `;

//    // Insertar justo debajo del slot (Desayuno/Almuerzo/etc.)
//    if (slot.nextSibling) {
//        dayBody.insertBefore(recipeCard, slot.nextSibling);
//    } else {
//        dayBody.appendChild(recipeCard);
//    }

//    const removeBtn = recipeCard.querySelector(".recipe-remove");
//    removeBtn.addEventListener("click", () => {
//        recipeCard.remove();
//        // C#: aquí también podrías avisar al servidor para borrar del plan semanal
//    });

//    // C#: aquí podrías guardar en un array JS y enviarlo al servidor
//    //     via fetch/AJAX o formularios ocultos.
//}


var Modal = document.getElementById('gridSystemModal')
Modal.addEventListener('show.bs.modal', function (event) {

    // Button that triggered the modal
    var button = event.relatedTarget

    // Extract info from data-bs-* attributes
    var dia = button.getAttribute('data-bs-dia')
    var tipo = button.getAttribute('data-bs-tipo')

    // If necessary, you could initiate an AJAX request here
    // and then do the updating in a callback.

    // Update the modal's content.
    var modalTitle = Modal.querySelector('.modal-title')
    //var modalBodyInput = Modal.querySelector('.modal-body input')

    modalTitle.textContent = 'Dia: ' + dia + ' tipo: ' + tipo
    //modalBodyInput.value = recipient
})
