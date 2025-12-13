(async function () {
    const mapa = L.map('mapaSuper');

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap'
    }).addTo(mapa);

    // 1) Ubicación del usuario (pedirá permiso)
    navigator.geolocation.getCurrentPosition(async (pos) => {
        const lat = pos.coords.latitude;
        const lon = pos.coords.longitude;

        const radioMetros = 1200; // ajusta: 800, 1200, 2000...
        mapa.setView([lat, lon], 15);

        //L.circleMarker([lat, lon], { radius: 6 }).addTo(mapa).bindPopup("Tú estás aquí");

        L.circleMarker([lat, lon], {
            radius: 6,
            color: '#000',        // borde
            weight: 2,
            fillColor: '#28a745', // relleno
            fillOpacity: 0.9
        }).addTo(mapa).bindPopup("Tú estás aquí");

        // 2) Consulta Overpass: SOLO supermercados cerca
        const query = `
    [out:json][timeout:25];
    (
    node["shop"="supermarket"](around:${radioMetros},${lat},${lon});
    way["shop"="supermarket"](around:${radioMetros},${lat},${lon});
    relation["shop"="supermarket"](around:${radioMetros},${lat},${lon});
    );
    out center tags;
    `;

        const url = "https://overpass-api.de/api/interpreter?data=" + encodeURIComponent(query);
        const resp = await fetch(url);
        const data = await resp.json();

        // 3) Pintar marcadores
        data.elements.forEach(e => {
            const p = e.type === "node"
                ? [e.lat, e.lon]
                : [e.center.lat, e.center.lon];

            const nombre = (e.tags && (e.tags.name || e.tags.brand)) || "Supermercado";

            // 🔴 Marcador de supermercado con color
            const iconoSupermercado = L.icon({
                iconUrl: "https://cdn-icons-png.flaticon.com/512/6905/6905745.png", // tu icono
                iconSize: [50, 50],
                iconAnchor: [16, 32],
                popupAnchor: [0, -32]
            });

            L.marker(p, { icon: iconoSupermercado })
                .addTo(mapa)
                .bindPopup(nombre);
        });

    }, () => {
        // Si el usuario no da permiso, pon un centro por defecto (ej: tu ciudad)
        mapa.setView([40.4168, -3.7038], 13);
    });
})();
