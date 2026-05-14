// Clinic Map with Leaflet.js and OpenStreetMap
class ClinicMap {
    constructor(containerId, latitude, longitude, clinicName, clinicAddress) {
        this.containerId = containerId;
        this.latitude = latitude;
        this.longitude = longitude;
        this.clinicName = clinicName;
        this.clinicAddress = clinicAddress;
        this.map = null;
        this.marker = null;
    }

    initialize() {
        // Check if coordinates are valid
        if (!this.latitude || !this.longitude) {
            document.getElementById(this.containerId).innerHTML = 
                '<div class="alert alert-warning"><i class="bi bi-exclamation-triangle me-2"></i>Location coordinates not available for this clinic.</div>';
            return;
        }

        // Initialize the map
        this.map = L.map(this.containerId).setView([this.latitude, this.longitude], 15);

        // Add OpenStreetMap tile layer
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors',
            maxZoom: 19,
            minZoom: 3
        }).addTo(this.map);

        // Create custom icon for clinic marker
        const clinicIcon = L.divIcon({
            className: 'custom-clinic-marker',
            html: '<div class="marker-pin"><i class="bi bi-hospital-fill"></i></div>',
            iconSize: [40, 40],
            iconAnchor: [20, 40],
            popupAnchor: [0, -40]
        });

        // Add marker for clinic location
        this.marker = L.marker([this.latitude, this.longitude], { icon: clinicIcon })
            .addTo(this.map)
            .bindPopup(this.createPopupContent())
            .openPopup();

        // Add circle to highlight the area
        L.circle([this.latitude, this.longitude], {
            color: '#0d6efd',
            fillColor: '#0d6efd',
            fillOpacity: 0.1,
            radius: 200
        }).addTo(this.map);
    }

    createPopupContent() {
        return `
            <div class="clinic-popup">
                <h6 class="fw-bold text-primary mb-2">
                    <i class="bi bi-hospital me-2"></i>${this.clinicName}
                </h6>
                <p class="small mb-2">
                    <i class="bi bi-geo-alt-fill text-danger me-2"></i>${this.clinicAddress}
                </p>
                <div class="d-flex gap-2 mt-3">
                    <a href="https://www.google.com/maps/dir/?api=1&destination=${this.latitude},${this.longitude}" 
                       target="_blank" 
                       class="btn btn-sm btn-primary rounded-pill">
                        <i class="bi bi-signpost-2 me-1"></i> Get Directions
                    </a>
                    <a href="https://www.openstreetmap.org/?mlat=${this.latitude}&mlon=${this.longitude}&zoom=15" 
                       target="_blank" 
                       class="btn btn-sm btn-outline-secondary rounded-pill">
                        <i class="bi bi-map me-1"></i> Open in OSM
                    </a>
                </div>
            </div>
        `;
    }

    // Method to update map size (useful for modals)
    invalidateSize() {
        if (this.map) {
            setTimeout(() => {
                this.map.invalidateSize();
            }, 100);
        }
    }

    // Method to fly to location with animation
    flyTo(latitude, longitude, zoom = 15) {
        if (this.map) {
            this.map.flyTo([latitude, longitude], zoom, {
                duration: 1.5
            });
        }
    }

    // Method to add route layer (if needed in future)
    addRoute(startLat, startLng, endLat, endLng) {
        if (this.map) {
            const routeLine = L.polyline([
                [startLat, startLng],
                [endLat, endLng]
            ], {
                color: '#0d6efd',
                weight: 4,
                opacity: 0.7,
                dashArray: '10, 10'
            }).addTo(this.map);

            // Fit map to show entire route
            this.map.fitBounds(routeLine.getBounds(), { padding: [50, 50] });
        }
    }

    // Destroy map instance
    destroy() {
        if (this.map) {
            this.map.remove();
            this.map = null;
        }
    }
}

// Initialize map when modal is shown
function initializeClinicMapModal(modalId, latitude, longitude, clinicName, clinicAddress) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.addEventListener('shown.bs.modal', function () {
            const mapContainer = modal.querySelector('.clinic-map-container');
            if (mapContainer && !mapContainer.dataset.initialized) {
                const map = new ClinicMap(
                    mapContainer.id,
                    latitude,
                    longitude,
                    clinicName,
                    clinicAddress
                );
                map.initialize();
                mapContainer.dataset.initialized = 'true';
                
                // Store map instance for later use
                modal.clinicMapInstance = map;
            } else if (modal.clinicMapInstance) {
                modal.clinicMapInstance.invalidateSize();
            }
        });
    }
}

// Initialize inline map (for detail pages)
function initializeInlineClinicMap(containerId, latitude, longitude, clinicName, clinicAddress) {
    const map = new ClinicMap(containerId, latitude, longitude, clinicName, clinicAddress);
    map.initialize();
    return map;
}
