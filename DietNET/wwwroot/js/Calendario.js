
const days = [
    "Lunes",
    "Martes",
    "Miércoles",
    "Jueves",
    "Viernes",
    "Sábado",
    "Domingo"
];

const meals = ["Desayuno", "Almuerzo", "Cena", "Snack"];

const plannerGrid = document.getElementById("plannerGrid");

days.forEach(dayName => {
    // Crear columna
    const dayCol = document.createElement("section");
    dayCol.className = "day-column";

    dayCol.innerHTML = `
    <header class="day-column__header">${dayName}</header>
    <div class="day-column__body"></div>
    `;

    const body = dayCol.querySelector(".day-column__body");

    // Crear los slots de comidas
    meals.forEach(mealName => {
        const slot = document.createElement("div");
        slot.className = "meal-slot";
        slot.innerHTML = `
    <button class="meal-chip" type="button">${mealName}</button>
    <button class="meal-add" type="button" aria-label="Añadir receta a ${mealName} ${dayName}"><i class="bi bi-plus"></i></button>
    `;
        body.appendChild(slot);
    });

    // (Opcional) añadir recetas ya guardadas para ese día

    plannerGrid.appendChild(dayCol);
});
