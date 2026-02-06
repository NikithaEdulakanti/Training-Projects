class HospitalMap {
    constructor(canvasId, nodes, mapImageUrl = null) {
        this.canvas = document.getElementById(canvasId);
        this.ctx = this.canvas.getContext('2d');
        this.nodes = nodes;
        this.nodeMap = new Map(nodes.map(n => [n.id, n]));

        // Background Image
        this.mapImage = null;
        if (mapImageUrl) {
            this.mapImage = new Image();
            this.mapImage.src = mapImageUrl;
            this.mapImage.onload = () => {
                this.isImageLoaded = true;
                this.draw();
            };
        }

        // Camera State
        this.camera = { x: 0, y: 0, zoom: 1 };
        this.isDragging = false;
        this.lastMouse = { x: 0, y: 0 };

        // Simulation State
        this.userPosition = null;
        this.userPath = [];
        this.isNavigating = false;
        this.isPaused = false;
        this.animationSpeed = 2; // pixels per frame

        // Event Listeners
        this.initEvents();

        // Initial Draw
        this.resize();
        window.addEventListener('resize', () => this.resize());

        // Start Animation Loop
        this.animate();
    }

    initEvents() {
        // Zoom (Wheel)
        this.canvas.addEventListener('wheel', (e) => {
            e.preventDefault();
            const zoomSensitivity = 0.001;
            const delta = -e.deltaY * zoomSensitivity;
            const newZoom = Math.min(Math.max(0.5, this.camera.zoom + delta), 4);

            // Zoom towards mouse pointer
            const rect = this.canvas.getBoundingClientRect();
            const mouseX = e.clientX - rect.left;
            const mouseY = e.clientY - rect.top;

            // Calculate world point under mouse before zoom
            const worldX = (mouseX - this.camera.x) / this.camera.zoom;
            const worldY = (mouseY - this.camera.y) / this.camera.zoom;

            this.camera.zoom = newZoom;

            // Adjust camera to keep world point under mouse
            this.camera.x = mouseX - worldX * this.camera.zoom;
            this.camera.y = mouseY - worldY * this.camera.zoom;
        });

        // Pan (Drag)
        this.canvas.addEventListener('mousedown', (e) => {
            this.isDragging = true;
            this.lastMouse = { x: e.clientX, y: e.clientY };
            this.canvas.style.cursor = 'grabbing';
        });

        window.addEventListener('mousemove', (e) => {
            if (this.isDragging) {
                const dx = e.clientX - this.lastMouse.x;
                const dy = e.clientY - this.lastMouse.y;
                this.camera.x += dx;
                this.camera.y += dy;
                this.lastMouse = { x: e.clientX, y: e.clientY };
            } else {
                // Tracking coordinates for mapping
                const rect = this.canvas.getBoundingClientRect();
                const mouseX = e.clientX - rect.left;
                const mouseY = e.clientY - rect.top;

                const worldX = Math.round((mouseX - this.camera.x) / this.camera.zoom);
                const worldY = Math.round((mouseY - this.camera.y) / this.camera.zoom);

                if (window.onMouseMoveCoord) window.onMouseMoveCoord(worldX, worldY);
            }
        });

        window.addEventListener('mouseup', (e) => {
            if (!this.isDragging) {
                // It was a click, not a pan
                const rect = this.canvas.getBoundingClientRect();
                const mouseX = e.clientX - rect.left;
                const mouseY = e.clientY - rect.top;

                // Important: Un-project camera to get World Coordinates
                const worldX = Math.round((mouseX - this.camera.x) / this.camera.zoom);
                const worldY = Math.round((mouseY - this.camera.y) / this.camera.zoom);

                console.log(`Clicked at World Coordinates: x=${worldX}, y=${worldY}`);

                // Visual feedback (optional but helpful)
                this.lastClickCoord = { x: worldX, y: worldY };
                if (window.onMapClick) window.onMapClick(worldX, worldY);
            }
            this.isDragging = false;
            this.canvas.style.cursor = 'grab';
        });
    }

    resize() {
        const container = this.canvas.parentElement;
        this.canvas.width = container.clientWidth;
        this.canvas.height = container.clientHeight;
        // Center View Initially
        if (this.nodes.length > 0 && !this.userPosition) {
            const startNode = this.nodes[0]; // Just center on first node for now
            this.centerOn(startNode.x, startNode.y);
        }
    }

    centerOn(worldX, worldY) {
        this.camera.x = this.canvas.width / 2 - worldX * this.camera.zoom;
        this.camera.y = this.canvas.height / 2 - worldY * this.camera.zoom;
    }

    startNavigation(pathIds) {
        if (!pathIds || pathIds.length === 0) return;

        this.userPath = pathIds.map(id => this.nodeMap.get(id));
        this.userPosition = { ...this.userPath[0] }; // Start at first node
        this.targetIndex = 1;
        this.isNavigating = true;
        this.isPaused = false;

        // Center camera on start
        this.centerOn(this.userPosition.x, this.userPosition.y);
    }

    togglePause() {
        if (this.isNavigating) {
            this.isPaused = !this.isPaused;
            return this.isPaused;
        }
        return false;
    }

    stopNavigation() {
        this.isNavigating = false;
        this.isPaused = false;
        this.userPosition = null;
        this.userPath = [];
    }

    animate() {
        // Update User Position
        if (this.isNavigating && !this.isPaused && this.userPath.length > 1) {
            const targetNode = this.userPath[this.targetIndex];

            const dx = targetNode.x - this.userPosition.x;
            const dy = targetNode.y - this.userPosition.y;
            const dist = Math.sqrt(dx * dx + dy * dy);

            if (dist < this.animationSpeed) {
                // Reached target node
                this.userPosition.x = targetNode.x;
                this.userPosition.y = targetNode.y;
                this.targetIndex++;

                if (this.targetIndex >= this.userPath.length) {
                    this.isNavigating = false; // Arrived
                    if (window.onArrival) window.onArrival();
                    else alert("You have arrived!");
                }
            } else {
                // Move towards target
                const moveX = (dx / dist) * this.animationSpeed;
                const moveY = (dy / dist) * this.animationSpeed;
                this.userPosition.x += moveX;
                this.userPosition.y += moveY;
            }

            // Follow Mode: Camera centers on user
            if (!this.isDragging) { // Allow user to override by panning
                // Smooth follow
                const targetCamX = this.canvas.width / 2 - this.userPosition.x * this.camera.zoom;
                const targetCamY = this.canvas.height / 2 - this.userPosition.y * this.camera.zoom;

                this.camera.x += (targetCamX - this.camera.x) * 0.1;
                this.camera.y += (targetCamY - this.camera.y) * 0.1;
            }

            // Real-Time Stats & Instructions
            this.updateLiveStats();

            if (window.onUserMove) window.onUserMove(Math.round(this.userPosition.x), Math.round(this.userPosition.y));
        }

        // Pulse Animation for marker
        this.markerPulse = (Math.sin(Date.now() / 300) + 1) / 2; // 0 to 1 pulsing

        this.draw();
        requestAnimationFrame(() => this.animate());
    }

    updateLiveStats() {
        if (!this.isNavigating) return;

        // Calculate total distance remaining
        let totalDist = 0;

        // Distance to current target
        const targetNode = this.userPath[this.targetIndex];
        const dx = targetNode.x - this.userPosition.x;
        const dy = targetNode.y - this.userPosition.y;
        totalDist += Math.sqrt(dx * dx + dy * dy);

        // Remaining nodes in path
        for (let i = this.targetIndex; i < this.userPath.length - 1; i++) {
            const n1 = this.userPath[i];
            const n2 = this.userPath[i + 1];
            const d = Math.sqrt(Math.pow(n2.x - n1.x, 2) + Math.pow(n2.y - n1.y, 2));
            totalDist += d;
        }

        const etaSeconds = Math.round(totalDist / this.animationSpeed / 3); // Arbitrary scale factor for "real" feel

        // Instructions
        let instruction = "Continue straight";
        const destinationName = this.userPath[this.userPath.length - 1].name;

        if (targetNode.type === 'Room') {
            instruction = targetNode.id === this.userPath[this.userPath.length - 1].id ? `Arriving at ${targetNode.name}` : `Heading towards ${targetNode.name}`;
        }
        else if (targetNode.id.includes('junction')) instruction = "Passing through junction";
        else instruction = `Heading towards ${destinationName}`;

        if (window.onLiveStatsUpdate) {
            window.onLiveStatsUpdate({
                distance: Math.round(totalDist),
                eta: etaSeconds,
                instruction: instruction
            });
        }
    }

    draw() {
        this.ctx.clearRect(0, 0, this.canvas.width, this.canvas.height);

        this.ctx.save();
        this.ctx.translate(this.camera.x, this.camera.y);
        this.ctx.scale(this.camera.zoom, this.camera.zoom);

        // Draw Background Image
        if (this.mapImage && this.mapImage.complete) {
            this.ctx.drawImage(this.mapImage, 0, 0);

            // Subtle dark overlay to keep path/nodes readable
            this.ctx.fillStyle = 'rgba(15, 23, 42, 0.4)';
            this.ctx.fillRect(0, 0, this.mapImage.width, this.mapImage.height);
        }

        // Draw connections (Hallways)
        this.ctx.strokeStyle = 'rgba(255, 255, 255, 0.2)';
        this.ctx.lineWidth = 4 / this.camera.zoom;
        this.ctx.lineCap = 'round';

        this.nodes.forEach(node => {
            if (node.neighbors) {
                node.neighbors.forEach(neighborId => {
                    const neighbor = this.nodeMap.get(neighborId);
                    if (neighbor) {
                        this.ctx.beginPath();
                        this.ctx.moveTo(node.x, node.y);
                        this.ctx.lineTo(neighbor.x, neighbor.y);
                        this.ctx.stroke();
                    }
                });
            }
        });

        // Draw Path (Static highlighted path)
        if (this.userPath.length > 0) {
            this.ctx.shadowColor = '#00d4ff';
            this.ctx.shadowBlur = 15;
            this.ctx.strokeStyle = '#00d4ff';
            this.ctx.lineWidth = 6 / this.camera.zoom;

            this.ctx.beginPath();
            this.ctx.moveTo(this.userPath[0].x, this.userPath[0].y);

            for (let i = 1; i < this.userPath.length; i++) {
                this.ctx.lineTo(this.userPath[i].x, this.userPath[i].y);
            }
            this.ctx.stroke();
            this.ctx.shadowBlur = 0;
        }

        // Draw Nodes
        this.nodes.forEach(node => {
            this.drawNode(node);
        });

        // Draw User
        if (this.userPosition) {
            // Glow pulse
            const glowSize = (10 + this.markerPulse * 15) / this.camera.zoom;
            const gradient = this.ctx.createRadialGradient(
                this.userPosition.x, this.userPosition.y, 2 / this.camera.zoom,
                this.userPosition.x, this.userPosition.y, glowSize
            );
            gradient.addColorStop(0, 'rgba(250, 204, 21, 0.6)');
            gradient.addColorStop(1, 'rgba(250, 204, 21, 0)');

            this.ctx.fillStyle = gradient;
            this.ctx.beginPath();
            this.ctx.arc(this.userPosition.x, this.userPosition.y, glowSize, 0, 2 * Math.PI);
            this.ctx.fill();

            // Solid marker
            this.ctx.beginPath();
            const r = 8 / this.camera.zoom;
            this.ctx.arc(this.userPosition.x, this.userPosition.y, r, 0, 2 * Math.PI);
            this.ctx.fillStyle = '#facc15';
            this.ctx.strokeStyle = '#ffffff';
            this.ctx.lineWidth = 2 / this.camera.zoom;
            this.ctx.fill();
            this.ctx.stroke();
        }

        this.ctx.restore();
    }

    drawNode(node) {
        const isRoom = node.type === 'Room' || node.type === 'Entrance';
        // Adjust size based on zoom to keep labels readable or nodes scalable
        const radius = (isRoom ? 10 : 5) / this.camera.zoom;

        this.ctx.beginPath();
        this.ctx.arc(node.x, node.y, Math.max(2, radius), 0, 2 * Math.PI);

        if (node.type === 'Entrance') {
            this.ctx.fillStyle = '#10b981';
        } else if (node.type === 'Room') {
            this.ctx.fillStyle = '#f72585';
        } else {
            this.ctx.fillStyle = '#64748b';
        }

        this.ctx.fill();

        // Labels for rooms/entrance
        if (isRoom) {
            this.ctx.fillStyle = '#f8fafc';
            // Adjust font size inversely to zoom to keep it readable, but clamp it
            const fontSize = Math.max(10, 14 / this.camera.zoom);
            this.ctx.font = `${fontSize}px Inter`;
            this.ctx.textAlign = 'center';
            this.ctx.fillText(node.name, node.x, node.y - (15 / this.camera.zoom));
        }
    }

    findPath(startId, endId) {
        const queue = [{ id: startId, path: [startId] }];
        const visited = new Set();

        while (queue.length > 0) {
            const { id, path } = queue.shift();

            if (id === endId) return path;

            if (visited.has(id)) continue;
            visited.add(id);

            const node = this.nodeMap.get(id);
            if (!node || !node.neighbors) continue;

            for (const neighborId of node.neighbors) {
                if (!visited.has(neighborId)) {
                    queue.push({ id: neighborId, path: [...path, neighborId] });
                }
            }
        }
        return null; // Should not happen in connected graph
    }
}
