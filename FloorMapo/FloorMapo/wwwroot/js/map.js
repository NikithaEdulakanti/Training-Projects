document.addEventListener('DOMContentLoaded', function () {
    // 1. Initialize Map
    const map = L.map('map', {
        crs: L.CRS.Simple,
        minZoom: -1,
        maxZoom: 3,
        zoomControl: false,
        attributionControl: false
    });

    const bounds = [[0, 0], [1000, 2000]];
    map.fitBounds(bounds);

    // 2. DRAW VECTOR FLOOR PLAN (Digital Twin)

    // Main Floor Boundary (Roughly matching the HCA plan shape)
    const floorBoundary = [
        [100, 400], [100, 1600], [300, 1800], [700, 1800],
        [900, 1600], [900, 400], [700, 200], [300, 200]
    ];
    L.polygon(floorBoundary, { className: 'floor-boundary' }).addTo(map);

    // Structural Walls/Zones
    const rooms = [
        { name: "RECEPTION", poly: [[400, 300], [400, 600], [500, 600], [500, 300]] },
        { name: "CONFERENCE A", poly: [[600, 300], [600, 600], [750, 600], [750, 300]] },
        { name: "CAFETERIA", poly: [[200, 1100], [200, 1400], [400, 1400], [400, 1100]] },
        { name: "DATA CENTER", poly: [[550, 1400], [550, 1700], [750, 1700], [750, 1400]] },
        { name: "OFFICE WING", poly: [[200, 650], [200, 1000], [450, 1000], [450, 650]] },
        { name: "STAIRWELL NORTH", poly: [[780, 200], [780, 400], [850, 400], [850, 200]] },
        { name: "FIRE EXIT B", poly: [[150, 1750], [150, 1850], [250, 1850], [250, 1750]] }
    ];

    rooms.forEach(room => {
        L.polygon(room.poly, { className: 'room-polygon' })
            .addTo(map)
            .bindTooltip(room.name, { className: 'custom-tooltip', direction: 'center', permanent: false });

        // Add subtle labels
        const center = L.polygon(room.poly).getBounds().getCenter();
        L.marker(center, {
            icon: L.divIcon({
                className: 'label-marker',
                html: `<div class="room-label">${room.name}</div>`
            }),
            interactive: false
        }).addTo(map);
    });

    // 3. Navigation Path Coordinates (Aligned with vectors)
    const pathCoords = [
        [450, 450], [450, 650], [550, 650], [550, 1050],
        [400, 1050], [350, 1250], [300, 1500], [250, 1700], [200, 1800]
    ];

    // 4. Draw Google Style Navigation Path (Blue Glowing Line)
    L.polyline(pathCoords, {
        color: '#4285f4',
        weight: 12,
        opacity: 0.6,
        lineCap: 'round',
        lineJoin: 'round',
        className: 'nav-path-line'
    }).addTo(map);

    L.polyline(pathCoords, {
        color: '#fff',
        weight: 16,
        opacity: 0.1,
        lineCap: 'round'
    }).addTo(map);

    // 5. User Marker (Google Blue Dot)
    const userIcon = L.divIcon({
        className: 'user-marker-icon',
        html: '<div class="user-heading"></div><div class="user-dot"></div>',
        iconSize: [20, 20],
        iconAnchor: [10, 10]
    });

    const userMarker = L.marker(pathCoords[0], { icon: userIcon }).addTo(map);

    // 6. Navigation Simulation Logic
    let currentStep = 0;
    const totalSteps = pathCoords.length;

    function updateNavigation() {
        if (currentStep >= totalSteps) {
            currentStep = 0;
        }

        const currentPos = pathCoords[currentStep];
        const nextPos = pathCoords[Math.min(currentStep + 1, totalSteps - 1)];

        const angle = Math.atan2(nextPos[1] - currentPos[1], nextPos[0] - currentPos[0]) * (180 / Math.PI);
        const headingElement = document.querySelector('.user-heading');
        if (headingElement) {
            headingElement.style.transform = `rotate(${angle + 90}deg)`;
        }

        userMarker.setLatLng(currentPos);
        map.panTo(currentPos, { animate: true, duration: 1.0 });

        updateUIText(currentStep);
        currentStep++;
    }

    function updateUIText(step) {
        const instructions = [
            "Exit Reception area",
            "Turn towards Main Corridor",
            "Pass Conference Room A",
            "Head toward Office Wing",
            "Turn toward Cafeteria",
            "Pass Cafeteria entrance",
            "Proceed through North Corridor",
            "Slight Left at Data Center",
            "Arrived at Fire Exit B"
        ];

        document.getElementById('nav-instruction').innerText = instructions[Math.min(step, instructions.length - 1)];
        const remaining = totalSteps - step - 1;
        document.getElementById('stat-eta').innerText = `${Math.max(1, remaining)} min`;
        document.getElementById('stat-dist').innerText = `${Math.max(0, remaining * 25)} m`;
    }

    setInterval(updateNavigation, 3000);
    updateNavigation();

    L.control.zoom({ position: 'bottomright' }).addTo(map);
});
