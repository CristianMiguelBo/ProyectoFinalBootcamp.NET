
document.addEventListener('DOMContentLoaded', function () {
    const tabs = document.querySelectorAll('.recipes-tab');
    const panels = document.querySelectorAll('.recipes-panel');

    tabs.forEach(tab => {
        tab.addEventListener('click', function () {

            // 1. Cambiar la pestaña activa
            tabs.forEach(t => t.classList.remove('active'));
            this.classList.add('active');

            // 2. Mostrar el panel correspondiente
            const targetSelector = this.getAttribute('data-target');

            panels.forEach(panel => {
                if ('#' + panel.id === targetSelector) {
                    panel.classList.remove('d-none');
                } else {
                    panel.classList.add('d-none');
                }
            });
        });
    });
});
