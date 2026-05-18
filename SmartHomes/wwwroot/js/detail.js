document.getElementById('purposeSelect')?.addEventListener('change', function () {
    document.getElementById('otherPurposeDiv').style.display =
        this.value === '4' ? 'block' : 'none';
});


var map = L.map('map', {
    center: [lat, lng],
    zoom: 14
});

L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png')
    .addTo(map);
// Fix broken default icon paths
delete L.Icon.Default.prototype._getIconUrl;
L.Icon.Default.mergeOptions({
    iconRetinaUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon-2x.png',
    iconUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-icon.png',
    shadowUrl: 'https://unpkg.com/leaflet@1.9.4/dist/images/marker-shadow.png',
});

var marker = L.marker([lat, lng]).addTo(map)
    .bindPopup("Property Location")
    .openPopup();
console.log(marker);

setTimeout(() => {
    map.invalidateSize();
    map.setView([lat, lng], 14);
}, 300);

async function computeProximityScore(lat, lng) {
    console.log("Starting proximity score for:", lat, lng);

    try {
        const query = `
            [out:json][timeout:15];
            (
                node["amenity"="hospital"](around:1500,${lat},${lng});
            );
            out;
        `;

        console.log("Sending query to Overpass...");

        const response = await fetch('https://overpass-api.de/api/interpreter', {
            method: 'POST',
            body: query
        });

        console.log("Response status:", response.status);
        const data = await response.json();
        console.log("Data received:", data);

    } catch (err) {
        console.error("Error:", err.message);
    }
}


async function computeProximityScore(lat, lng) {
    const card = document.getElementById('neighborhood-score-card');
    const loadingEl = document.getElementById('proximity-loading');
    const resultEl = document.getElementById('proximity-result');

    try {
        // Build Overpass query
        const query = `
            [out:json][timeout:15];
            (
                node["amenity"="hospital"](around:1500,${lat},${lng});
                node["amenity"="clinic"](around:1500,${lat},${lng});
                node["amenity"="school"](around:1000,${lat},${lng});
                node["amenity"="kindergarten"](around:1000,${lat},${lng});
                node["shop"="supermarket"](around:800,${lat},${lng});
                node["shop"="convenience"](around:800,${lat},${lng});
                node["highway"="bus_stop"](around:500,${lat},${lng});
                node["amenity"="restaurant"](around:500,${lat},${lng});
                node["amenity"="cafe"](around:500,${lat},${lng});
                node["leisure"="park"](around:1000,${lat},${lng});
                node["leisure"="garden"](around:1000,${lat},${lng});
            );
            out;
        `;

        const response = await fetch('https://overpass-api.de/api/interpreter', {
            method: 'POST',
            body: query
        });

        const data = await response.json();
        const elements = data.elements;

        // Categorize results
        const counts = {
            hospital: 0, school: 0, supermarket: 0,
            busStop: 0, food: 0, park: 0
        };

        elements.forEach(el => {
            const a = el.tags?.amenity;
            const s = el.tags?.shop;
            const h = el.tags?.highway;
            const l = el.tags?.leisure;

            if (a === 'hospital' || a === 'clinic') counts.hospital++;
            else if (a === 'school' || a === 'kindergarten') counts.school++;
            else if (s === 'supermarket' || s === 'convenience') counts.supermarket++;
            else if (h === 'bus_stop') counts.busStop++;
            else if (a === 'restaurant' || a === 'cafe') counts.food++;
            else if (l === 'park' || l === 'garden') counts.park++;
        });

        // Compute score
        let score = 0;
        const breakdown = [];

        // Hospital/Clinic — 20pts
        if (counts.hospital >= 1) {
            score += 20;
            breakdown.push({ label: 'Medical', icon: 'bi-hospital', pts: 20, found: counts.hospital });
        } else {
            breakdown.push({ label: 'Medical', icon: 'bi-hospital', pts: 0, found: 0 });
        }

        // School — 20pts
        if (counts.school >= 1) {
            score += 20;
            breakdown.push({ label: 'Education', icon: 'bi-mortarboard', pts: 20, found: counts.school });
        } else {
            breakdown.push({ label: 'Education', icon: 'bi-mortarboard', pts: 0, found: 0 });
        }

        // Supermarket — 20pts
        if (counts.supermarket >= 1) {
            score += 20;
            breakdown.push({ label: 'Shopping', icon: 'bi-cart', pts: 20, found: counts.supermarket });
        } else {
            breakdown.push({ label: 'Shopping', icon: 'bi-cart', pts: 0, found: 0 });
        }

        // Bus Stop — 15pts
        if (counts.busStop >= 1) {
            score += 15;
            breakdown.push({ label: 'Transport', icon: 'bi-bus-front', pts: 15, found: counts.busStop });
        } else {
            breakdown.push({ label: 'Transport', icon: 'bi-bus-front', pts: 0, found: 0 });
        }

        // Food — 10pts
        if (counts.food >= 3) {
            score += 10;
            breakdown.push({ label: 'Dining', icon: 'bi-cup-straw', pts: 10, found: counts.food });
        } else if (counts.food >= 1) {
            score += 5;
            breakdown.push({ label: 'Dining', icon: 'bi-cup-straw', pts: 5, found: counts.food });
        } else {
            breakdown.push({ label: 'Dining', icon: 'bi-cup-straw', pts: 0, found: 0 });
        }

        // Park — 15pts
        if (counts.park >= 1) {
            score += 15;
            breakdown.push({ label: 'Green Space', icon: 'bi-tree', pts: 15, found: counts.park });
        } else {
            breakdown.push({ label: 'Green Space', icon: 'bi-tree', pts: 0, found: 0 });
        }

        // Determine band
        let band, badgeClass, bandIcon;
        if (score >= 80) {
            band = 'Excellent Neighborhood';
            badgeClass = 'bg-success';
            bandIcon = '🟢';
        } else if (score >= 60) {
            band = 'Good Neighborhood';
            badgeClass = 'bg-primary';
            bandIcon = '🔵';
        } else if (score >= 40) {
            band = 'Average Neighborhood';
            badgeClass = 'bg-warning text-dark';
            bandIcon = '🟡';
        } else {
            band = 'Limited Amenities';
            badgeClass = 'bg-danger';
            bandIcon = '🔴';
        }

        // Render
        loadingEl.classList.add('d-none');
        resultEl.innerHTML = `
            <div class="d-flex align-items-center justify-content-between mb-3">
                <div>
                    <span class="fs-2 fw-bold">${score}</span>
                    <span class="text-muted">/100</span>
                </div>
                <span class="badge ${badgeClass} fs-6 px-3 py-2">${bandIcon} ${band}</span>
            </div>
            <div class="row g-2">
                ${breakdown.map(b => `
                    <div class="col-4">
                        <div class="border rounded p-2 text-center ${b.pts > 0 ? 'border-success-subtle bg-success-subtle' : 'border-secondary-subtle bg-light'}">
                            <i class="bi ${b.icon} fs-5 ${b.pts > 0 ? 'text-success' : 'text-secondary'}"></i>
                            <div class="small fw-semibold mt-1">${b.label}</div>
                            <div class="small text-muted">${b.found > 0 ? b.found + ' nearby' : 'None found'}</div>
                            <div class="small fw-bold ${b.pts > 0 ? 'text-success' : 'text-secondary'}">${b.pts}pts</div>
                        </div>
                    </div>
                `).join('')}
            </div>
        `;
        resultEl.classList.remove('d-none');

    } catch (err) {
        loadingEl.innerHTML = '<span class="text-muted small">Neighborhood data unavailable</span>';
        console.error('Proximity score error:', err);
    }
}

// Trigger on page load
computeProximityScore(lat, lng);