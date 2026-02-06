// HOSPITAL MANAGEMENT - SIMPLE CORE LOGIC
console.log("Hospital Management: System Loaded.");

// ---------------- GLOBAL ERROR HANDLER ----------------
window.onerror = function (msg, url, line, col, error) {
    if (window.showNotification)
        showNotification("System Error: " + msg, "error");
    console.error("Critical Global Error:", { msg, url, line, col, error });
    return false;
};

// ---------------- GLOBAL STATE ----------------
let currentUpdateId = null;
let currentPromoteId = null;

window.allAdmissions = window.allAdmissions || [];
window.allBeds = window.allBeds || [];
window.waitingList = window.waitingList || [];

// ---------------- GLOBAL UTILS ----------------
// Voice Alert logic (exposed globally)
// Voice Alert logic (exposed globally)
window.speakWarning = function (text) {
    if (!('speechSynthesis' in window)) return;

    const speak = () => {
        const utterance = new SpeechSynthesisUtterance(text);
        utterance.lang = 'en-US';
        utterance.rate = 1.0;
        utterance.pitch = 1.0;
        utterance.volume = 1.0; // Force max volume

        const voices = window.speechSynthesis.getVoices();
        // Priority: Google US English -> Any English -> First Available
        const preferredVoice = voices.find(v => v.name.includes('Google US English')) ||
            voices.find(v => v.lang.startsWith('en')) ||
            voices[0];

        if (preferredVoice) utterance.voice = preferredVoice;

        // Cancel previous stack to speak immediately
        window.speechSynthesis.cancel();
        window.speechSynthesis.speak(utterance);

        // Chrome bug workaround: infinite resume if stuck
        window.speechSynthesis.resume();
    };

    // If voices are already loaded, speak immediately
    if (window.speechSynthesis.getVoices().length > 0) {
        speak();
    } else {
        // Wait for voices to load
        window.speechSynthesis.onvoiceschanged = () => {
            speak();
            // Remove listener to avoid multi-trigger
            window.speechSynthesis.onvoiceschanged = null;
        };
    }
};

window.showNotification = function (message, type = 'info') {
    const container = document.getElementById('hc-notification-container');
    if (!container) return;

    // Voice Alert for Errors/Warnings
    if (type === 'error' || type === 'warning' || message.toLowerCase().includes('warning')) {
        speakWarning("Warning. " + message);
    }

    const toast = document.createElement('div');
    toast.className = `hc-toast toast-${type}`;
    // Add glass/3D effect to toast if needed via CSS, here just structure
    toast.style.background = 'var(--bg-card)';
    toast.style.color = 'var(--text-main)';
    toast.style.borderLeft = `4px solid var(--${type === 'error' ? 'accent-1' : 'accent-success'})`;
    toast.style.boxShadow = 'var(--shadow-float)';

    toast.innerHTML = `
        <div class="toast-content" style="display:flex; align-items:center; gap:10px;">
             <i class="fa-solid ${type === 'error' ? 'fa-circle-exclamation' : 'fa-circle-check'}" style="color:var(--${type === 'error' ? 'accent-1' : 'accent-success'})"></i>
             <span>${message}</span>
        </div>
    `;

    container.appendChild(toast);

    setTimeout(() => {
        toast.style.opacity = '0';
        setTimeout(() => toast.remove(), 500);
    }, 5000);
};

function getTodayDate() {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return today;
}

function getWardName(v) {
    return ['General', 'ICU', 'Emergency', 'Surgical', 'Isolation Ward'][v] || 'Ward';

}

// ---------------- PREDICTIVE ANALYTICS ----------------
window.wardPredictions = {};

async function fetchPredictions() {
    try {
        const res = await fetch('/Reports/GetBedPredictions');
        if (res.ok) {
            window.wardPredictions = await res.json();
            renderLiveBedsGrid(); // Re-render to show badges
        }
    } catch (e) {
        console.error("Failed to fetch predictions", e);
    }
}

// ---------------- LIVE BEDS GRID (Matches LiveBeds.cshtml 3D Style) ----------------
function renderLiveBedsGrid() {
    const container = document.querySelector('.ward-zones-container');
    if (!container) return; // Not on LiveBeds page

    container.innerHTML = '';
    const wards = [...new Set(allBeds.map(b => getWardName(b.ward)))];

    wards.forEach(ward => {
        const beds = allBeds.filter(b => getWardName(b.ward) === ward);
        // Sort beds specifically by number
        beds.sort((a, b) => a.bedNumber - b.bedNumber);

        const freeCount = beds.filter(b => b.status === 0).length;

        // Prediction Badge Logic
        let predictionHtml = '';
        if (freeCount === 0 && window.wardPredictions[ward]) {
            predictionHtml = `
                <div class="prediction-badge" style="margin-top:10px; background:rgba(255,255,255,0.1); padding:5px 10px; border-radius:10px; font-size:0.8rem; color:var(--text-muted); display:flex; align-items:center; gap:5px;">
                    <i class="fa-solid fa-clock-rotate-left" style="color:var(--accent-3);"></i>
                    <span>Next available: <b style="color:var(--text-main);">${window.wardPredictions[ward]}</b></span>
                </div>
            `;
        } else if (freeCount > 0) {
            predictionHtml = `
                <div class="prediction-badge" style="margin-top:10px; opacity:0.6; font-size:0.8rem; color:var(--text-muted);">
                    <i class="fa-solid fa-bolt"></i> Available Now
                </div>
            `;
        }

        const block = document.createElement('div');
        block.className = 'ward-block glass-card';
        block.innerHTML = `
            <div class="ward-info" style="display:block;">
                <div style="display:flex; justify-content:space-between; align-items:center;">
                    <h2 style="font-family:'Outfit'; margin-bottom:0; color:var(--primary-dark);">${ward}</h2>
                    <span class="status-badge status-available" style="background:var(--bg-base); color:${freeCount > 0 ? 'var(--accent-success)' : 'var(--text-muted)'}; border:1px solid rgba(255,255,255,0.6); box-shadow:var(--shadow-out); padding:5px 15px; border-radius:20px; font-weight:700; font-size:0.85rem;">
                         <i class="fa-solid ${freeCount > 0 ? 'fa-check' : 'fa-ban'}" style="margin-right:5px;"></i> ${freeCount} / ${beds.length} Available
                    </span>
                </div>
                ${predictionHtml}
            </div>
            <div class="bed-grid-simple"></div>
        `;

        const grid = block.querySelector('.bed-grid-simple');

        beds.forEach(bed => {
            let statusClass = 'is-occupied';
            let iconClass = 'fa-bed';

            if (bed.status === 0) { statusClass = 'is-available'; iconClass = 'fa-bed'; }
            else if (bed.status === 1) { statusClass = 'is-occupied'; iconClass = 'fa-bed-pulse'; }
            else if (bed.status === 2) { statusClass = 'is-cleaning'; iconClass = 'fa-broom'; }
            else if (bed.status === 3) { statusClass = 'is-maintenance'; iconClass = 'fa-screwdriver-wrench'; }

            const item = document.createElement('div');
            item.className = `bed-item ${statusClass}`;
            item.title = `Bed ${bed.bedNumber}`;

            // Provide bedId for later lookups (used by surge mode)
            item.dataset.bedId = bed.id || bed.Id;

            // Determine if this bed is occupied by a COVID-19 patient
            // Determine if this bed is occupied by a COVID-19 patient
            // Determine if this bed is occupied by a COVID-19 patient
            const bedIdStr = String(bed.id || bed.Id);
            const adm = window.allAdmissions.find(a => {
                const aBedId = String(a.bedId || a.BedId || (a.bed && (a.bed.id || a.bed.Id)) || '');
                return aBedId === bedIdStr && !(a.isDischarged || a.IsDischarged);
            });

            let isCovid = false;
            // Debug Log for every bed to see what is happening
            if (adm) {
                // Normalize various JSON shapes and casing
                const condRaw = (adm.patient && (adm.patient.medicalCondition ?? adm.patient.medicalcondition))
                    || (adm.Patient && (adm.Patient.MedicalCondition ?? adm.Patient.medicalCondition))
                    || '';

                const cond = String(condRaw).toLowerCase().trim();

                // Match "covid", "covid-19", "coronavirus", "corona", and typos like "cvoid"
                const covidRegex = /covid|cvoid|corona/i;

                if (covidRegex.test(cond)) {
                    isCovid = true;
                }

                console.log(`[DEBUG_BED] Bed:${bed.bedNumber} | Pt:${adm.patient?.name || adm.Patient?.Name} | CondRaw:"${condRaw}" | isCovid:${isCovid}`);
            } else {
                if (bed.status === 1) console.log(`[DEBUG_BED] Bed:${bed.bedNumber} is OCCUPIED but NO ADMISSION FOUND (Pt search failed)`);
            }

            item.dataset.isCovid = isCovid ? '1' : '0';

            // Only clickable if not cleaning/maintenance (or maintenance shows toast)
            item.onclick = () => openBedDetails(bed.id);

            // Inner HTML matching the Razor logic
            item.innerHTML = `
                <i class="fa-solid ${iconClass} bed-icon-large"></i>
                <div class="bed-number">${bed.bedNumber}</div>
                ${(adm && adm.patient && adm.patient.medicalCondition) ?
                    `<div style="font-size:0.6rem; color:var(--text-muted); position:absolute; bottom:2px; width:100%; text-align:center; overflow:hidden; white-space:nowrap; text-overflow:ellipsis;">${adm.patient.medicalCondition}</div>`
                    : ''}
            `;


            // Add Nurse Call Button for Occupied Beds
            if (bed.status === 1) {
                const btn = document.createElement('button');
                btn.onclick = (e) => { e.stopPropagation(); triggerNurseCall(bed.id, bed.bedNumber); };
                btn.style.cssText = "position:absolute; top:5px; right:5px; background:rgba(255,0,0,0.8); color:white; border:none; border-radius:50%; width:24px; height:24px; cursor:pointer; z-index:10;";
                btn.title = "Call Nurse";
                btn.innerHTML = '<i class="fa-solid fa-bell"></i>';
                item.appendChild(btn);
            }

            // Re-attach tooltip logic for occupied beds if needed (simplified here)
            if (bed.status === 1) {
                const adm2 = adm;
                if (adm2 && adm2.patient) {
                    const tooltip = document.createElement('div');
                    tooltip.className = 'bed-tooltip';
                    tooltip.style.cssText = 'z-index:100; box-shadow:var(--shadow-float); position:absolute; bottom:100%; left:50%; transform:translateX(-50%); width:max-content; display:none;';
                    tooltip.innerHTML = `
                <div class="tooltip-header" style="background:var(--primary); color:white; padding:5px 10px; border-radius:5px 5px 0 0;">
                    <span class="patient-name"><i class="fa-solid fa-user"></i> ${adm2.patient.name}</span>
                </div>
                `;
                    item.appendChild(tooltip);
                }
            }

            grid.appendChild(item);
        });

        container.appendChild(block);
    });
}

// ---------------- SIGNALR ----------------
let connection = null;
if (typeof signalR !== 'undefined') {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/bedHub")
        .withAutomaticReconnect()
        .build();
}

async function startSignalR() {
    if (!connection) return;
    try {
        await connection.start();
        console.log("Live Sync: Active");
    } catch {
        setTimeout(startSignalR, 5000);
    }
}

if (connection) {

    // 🔄 Bed status updates (already working)
    connection.on("ReceiveBedUpdate", bed => {
        const idx = allBeds.findIndex(b => b.id === bed.id);
        if (idx !== -1) {
            allBeds[idx] = bed;
        } else {
            allBeds.push(bed);
        }

        renderLiveBedsGrid();
        populateBedSelects();
        updateDashboardStats?.();
    });

    // 🔔 REAL-TIME NOTIFICATIONS (THIS WAS MISSING)
    connection.on("ReceiveNotification", (message, type) => {
        console.log("🔔 SignalR Notification:", message, type);

        // Voice Alert for CRITICAL triage
        if (message.toLowerCase().includes("critical")) {
            console.log("🔊 Speaking Critical Alert:", message);
            window.speakWarning("Attention. " + message);
        }

        // Toast popup (top-right)
        if (window.showNotification) {
            window.showNotification(message, type);
        }

        // Notification bell + history panel
        if (typeof addNotification === "function") {
            addNotification(message, type);
        }
    });

    // 🚨 NURSE CALLS
    connection.on("ReceiveNurseCall", (bedId, msg) => {
        console.log("🔔 Nurse Call:", msg);
        window.speakWarning("Nurse Call. " + msg);
        if (window.showNotification) {
            window.showNotification("🔔 " + msg, "warning");
        }
        if (typeof addNotification === "function") {
            addNotification(msg, "warning");
        }
    });

    // --- PUBLIC API ---
    window.triggerNurseCall = function (bedId, bedNum) {
        connection.invoke("TriggerNurseCall", bedId, "Assistance required at Bed " + bedNum).catch(err => console.error(err));
    };
}

// ---------------- NOTIFICATIONS ----------------
window.addNotification = function (message, type) {
    const list = document.getElementById('notif-list');
    const badge = document.getElementById('notif-badge');

    // Remove "no notifications" text if present
    const noNotif = list ? list.querySelector('.no-notif') : null;
    if (noNotif) noNotif.remove();

    if (list) {
        // Create item
        const item = document.createElement('div');
        item.className = 'notif-item';
        item.style.padding = '10px 15px';
        item.style.borderBottom = '1px solid rgba(0,0,0,0.05)';
        item.style.display = 'flex';
        item.style.alignItems = 'center';
        item.style.gap = '10px';

        // Icon based on type
        let icon = 'fa-circle-info';
        let color = 'var(--primary)';
        if (type === 'warning' || type === 'error') { icon = 'fa-triangle-exclamation'; color = 'var(--accent-1)'; }
        else if (type === 'success') { icon = 'fa-circle-check'; color = 'var(--accent-success)'; }

        item.innerHTML = `
                <i class="fa-solid ${icon}" style="color:${color}; font-size:1.1rem;"></i>
                    <div>
                        <p style="font-size:0.85rem; margin:0; line-height:1.3; color:var(--text-main);">${message}</p>
                        <span style="font-size:0.7rem; color:var(--text-muted);">${new Date().toLocaleTimeString()}</span>
                    </div>
            `;

        // Prepend
        list.prepend(item);
    }

    // Update Badge
    if (badge) {
        let count = parseInt(badge.innerText) || 0;
        count++;
        badge.innerText = count;
        badge.style.display = 'block';

        // Pulse animation
        badge.classList.remove('pulse-badge');
        void badge.offsetWidth; // trigger reflow
        badge.classList.add('pulse-badge');
    }
};

// (Duplicate function removed)

// ---------------- BED DETAILS MODAL ----------------
window.openBedDetails = function (bedId) {
    const bed = allBeds.find(b => b.id === bedId);
    if (!bed) return;

    // Modals
    const modal = document.getElementById('bedModal');
    const body = document.getElementById('modalBody');
    if (!modal || !body) return;

    modal.style.display = 'block';

    let html = `
        <h2 style="color:white;">Unit ${bed.bedNumber}</h2>
        <p style="color:var(--text-muted);">${getWardName(bed.ward)}</p>
        <hr/>
            `;

    // ⛔ Maintenance → SHOW MODAL WITH UNBLOCK OPTION
    if (bed.status === 3) {
        html += `
            <div class="info-box maintenance" style="background:#fefce8; color:#a16207; border:1px solid #fde047; padding:15px; border-radius:8px;">
                <p><strong><i class="fa-solid fa-triangle-exclamation"></i> Under Maintenance</strong></p>
                <small>This bed is blocked from allocation.</small>
            </div>
                <button class="btn-primary" style="background:#16a34a; width:100%; margin-top:10px;"
                    onclick="toggleMaintenance(${bed.id})">
                    <i class="fa-solid fa-check"></i> MAINTENANCE COMPLETE
                </button>
            `;
    }

    // OCCUPIED
    else if (bed.status === 1) {
        const adm = allAdmissions.find(a => a.bedId === bed.id && !a.isDischarged);
        html += `
            <div class="info-box occupied">
                <p>Patient Occupied</p>
                <strong>${adm?.patient?.name || 'Unknown'}</strong>
                <div style="font-size:0.8rem; margin-top:5px; color:#cbd5e1;">${adm?.patient?.medicalCondition || ''}</div>
            </div>
            
            <!-- VITALS SIMULATION -->
            <div style="margin-top:15px; background:rgba(0,0,0,0.3); border-radius:8px; padding:10px; border:1px solid rgba(255,255,255,0.1);">
                <div style="display:flex; justify-content:space-between; margin-bottom:5px;">
                    <span style="color:#ef4444;"><i class="fa-solid fa-heart-pulse"></i> <b id="sim-hr">--</b> BPM</span>
                    <span style="color:#3b82f6;"><i class="fa-solid fa-lungs"></i> <b id="sim-spo2">--</b>%</span>
                </div>
                <canvas id="vitalsCanvas" width="300" height="60" style="width:100%; height:60px;"></canvas>
            </div>
            


            `;
        setTimeout(startVitalsSimulation, 100); // Start after render
    }

    // CLEANING → AUTHORISE
    else if (bed.status === 2) {
        html += `
            <div class="info-box cleaning">
                <p>Bed under cleaning</p>
                <small>Auto release in 30 seconds</small>
            </div>
                <button class="btn-primary" onclick="authorizeBed(${bed.id})">
                    AUTHORISE TO USE
                </button>
            `;
    }

    // AVAILABLE
    else {
        html += `
            <div class="info-box available">
                Ready for allocation
            </div>
            <button class="btn-primary"
                onclick="startIntake(${bed.id})">
                START INTAKE
            </button>
            <button class="btn-secondary" style="margin-top:10px; width:100%; background:#78716c; color:white;"
                onclick="toggleMaintenance(${bed.id})">
                <i class="fa-solid fa-screwdriver-wrench"></i> REPORT ISSUE / BLOCK
            </button>
            `;
    }

    body.innerHTML = html;
};

// ---------------- MAINTENANCE ----------------
window.toggleMaintenance = async function (bedId) {
    if (!confirm("Are you sure you want to change the maintenance status of this bed?")) return;

    try {
        const fd = new FormData();
        fd.append("bedId", bedId);
        fd.append("reason", "Manual Report");

        const res = await fetch('/Admissions/ToggleMaintenance', {
            method: 'POST',
            body: fd
        });

        if (!res.ok) throw new Error("Request failed");

        const result = await res.json();

        closeModal('bedModal');
        // Notification handled by SignalR

        if (!result.success) alert(result.message);

    } catch (e) {
        console.error(e);
        alert("Action failed. See console for details.");
    }
};

// ---------------- AUTHORISE CLEANING ----------------
window.authorizeBed = function (bedId) {
    if (!confirm("Authorize this bed for immediate use?")) return;

    closeModal('bedModal');

    const form = document.createElement('form');
    form.method = 'POST';
    form.action = '/Admissions/CompleteCleaning';

    const input = document.createElement('input');
    input.type = 'hidden';
    input.name = 'bedId';
    input.value = bedId;

    form.appendChild(input);
    document.body.appendChild(form);
    form.submit();
};

// ---------------- VITALS SIMULATION ----------------
let vitalsInterval = null;
let animationFrame = null;

function startVitalsSimulation() {
    const canvas = document.getElementById('vitalsCanvas');
    const hrEl = document.getElementById('sim-hr');
    const spoEl = document.getElementById('sim-spo2');

    if (!canvas) return; // Modal closed or different tab

    const ctx = canvas.getContext('2d');
    let x = 0;
    let y = 30;

    // Reset
    if (vitalsInterval) clearInterval(vitalsInterval);
    if (animationFrame) cancelAnimationFrame(animationFrame);

    // Numeric Update Loop (Every 1s)
    vitalsInterval = setInterval(() => {
        if (!document.getElementById('vitalsCanvas')) {
            clearInterval(vitalsInterval);
            return;
        }

        // Random normal ranges
        const hr = 60 + Math.floor(Math.random() * 40);
        const spo = 95 + Math.floor(Math.random() * 5);

        hrEl.innerText = hr;
        spoEl.innerText = spo;

        // Color alert
        hrEl.style.color = hr > 90 ? '#ef4444' : '#22c55e';

    }, 1000);

    // Waveform Animation Loop
    ctx.clearRect(0, 0, 300, 60);
    ctx.strokeStyle = '#22c55e';
    ctx.lineWidth = 2;
    ctx.beginPath();
    ctx.moveTo(0, 30);

    function draw() {
        if (!document.getElementById('vitalsCanvas')) return;

        x += 2;
        if (x > 300) {
            x = 0;
            ctx.clearRect(0, 0, 300, 60);
            ctx.beginPath();
            ctx.moveTo(0, 30);
        }

        // Simple EKG Simulation
        let noise = (Math.random() - 0.5) * 5;
        if (x % 50 < 10) noise = (Math.random() - 0.5) * 20; // QRS Complex

        y = 30 + noise;

        ctx.lineTo(x, y);
        ctx.stroke();

        animationFrame = requestAnimationFrame(draw);
    }
    draw();
}

// ---------------- SURGE MODE ----------------
window.toggleSurgeMode = window.toggleCrisisMode = function () {

    const body = document.body;
    body.classList.toggle('crisis-mode');
    const isCrisis = body.classList.contains('crisis-mode');

    // Force update all bed visuals immediately
    document.querySelectorAll('.bed-item').forEach(item => {
        // Remove old animation if any
        item.style.animation = 'none';
        item.offsetHeight; /* trigger reflow */

        // Only pulse beds occupied by COVID-19 patients when in surge mode
        if (isCrisis && item.classList.contains('is-occupied') && item.dataset.isCovid === '1') {
            item.style.animation = 'pulse-red 1.5s infinite';
        } else {
            // Ensure non-target beds are not animated
            item.style.animation = '';
        }
    });

    if (isCrisis) {
        if (window.speakWarning) speakWarning("Surge Capacity Protocol Activated.");
        window.showNotification("SURGE MODE ACTIVATED (COVID beds only)", "warning");
    } else {
        window.showNotification("Surge Mode Deactivated", "success");
    }
};

// ---------------- VOICE COMMANDS ----------------
window.startVoiceRecognition = function () {
    if (!('webkitSpeechRecognition' in window)) {
        alert("Voice commands are not supported in this browser. Try Chrome.");
        return;
    }

    const recognition = new webkitSpeechRecognition();
    recognition.lang = 'en-US';
    recognition.interimResults = false;
    recognition.maxAlternatives = 1;

    const btn = document.getElementById('voiceBtn');
    btn.style.color = '#ef4444'; // Red showing listening
    btn.classList.add('pulse');

    recognition.start();

    recognition.onresult = (event) => {
        const command = event.results[0][0].transcript.toLowerCase().trim();
        console.log('Voice Command:', command);

        if (window.showNotification)
            showNotification(`Heard: "${command}"`, 'info');

        // ACTIONS
        if (command.includes('dashboard') || command.includes('home')) {
            showNotification("Navigating to Dashboard...", "success");
            setTimeout(() => window.location.href = '/Home/Index', 1000);
        }
        else if (command.includes('map') || command.includes('floor')) {
            showNotification("Navigating to Floor Map...", "success");
            setTimeout(() => window.location.href = '/Home/FloorMap', 1000);
        }
        else if (command.includes('patient') || command.includes('list')) {
            showNotification("Navigating to Patient List...", "success");
            setTimeout(() => window.location.href = '/Home/Patients', 1000);
        }
        else if (command.includes('surge') || command.includes('crisis')) {
            toggleCrisisMode();
            const mode = document.body.classList.contains('crisis-mode') ? "Activated" : "Deactivated";
            showNotification(`Surge Mode ${mode} `, 'warning');
        }
        else {
            showNotification("Command not recognized. Try 'Go to Map' or 'Patient List'", "warning");
            if (window.speakWarning) speakWarning("Command not recognized.");
        }
    };

    recognition.onend = () => {
        btn.style.color = 'var(--primary)';
        btn.classList.remove('pulse');
    };

    recognition.onerror = (event) => {
        // Ignore 'no-speech' (common timeout) but notify user
        if (event.error === 'no-speech') {
            btn.style.color = 'var(--primary)';
            btn.classList.remove('pulse');
            showNotification("Didn't hear anything. Try again.", "warning");
            return;
        }

        console.error("Voice Error", event.error);
        btn.style.color = 'var(--primary)';
        btn.classList.remove('pulse');

        if (event.error === 'not-allowed') {
            alert("⚠️ Microphone Access Denied!\n\nPlease allow microphone access in your browser settings (Top Left Lock Icon) to use Voice Commands.");
        } else {
            alert("Voice Error: " + event.error);
        }
    };
};

// ---------------- QR CODE ----------------


// ---------------- WAITING LIST ----------------
window.openPromote = function (id) {
    const entryId = parseInt(id);
    const e = waitingList.find(x => parseInt(x.id || x.Id) === entryId);

    if (!e) {
        showNotification("Waiting list entry not found.", "error");
        return;
    }

    currentPromoteId = entryId;

    document.getElementById('promotePatientName').innerText = e.patientName;
    document.getElementById('promotePatientCondition').innerText = e.medicalCondition;
    document.getElementById('promoteModal').style.display = 'block';

    populateBedSelects();
};

window.confirmPromote = function () {
    const bedId = document.getElementById('promoteBedSelect').value;
    if (!bedId || !currentPromoteId) return;

    document.getElementById('promoteWaitlistId').value = currentPromoteId;
    document.getElementById('promoteBedId').value = bedId;
    document.getElementById('promoteForm').submit();
};

// ---------------- BED SELECT DROPDOWNS ----------------
function populateBedSelects() {
    const selects = [
        document.getElementById('promoteBedSelect'),
        document.getElementById('extendBedSelect')
    ];

    selects.forEach(s => {
        if (!s) return;
        s.innerHTML = '<option value="">-- Select Bed --</option>';

        allBeds.forEach(b => {
            const o = document.createElement('option');
            o.value = b.id;
            o.text = `Unit ${b.bedNumber} (${b.status === 0 ? 'Available' : 'Occupied'})`;
            s.appendChild(o);
        });
    });
}

// ---------------- INIT ----------------
document.addEventListener('DOMContentLoaded', () => {
    populateBedSelects();
    startSignalR();
    fetchPredictions(); // Fetch bed availability forecasts
    console.log("Hospital Management: Initialization Complete.");
});


//setTimeout(() => {
//    window.showNotification("Test notification working", "success");
//}, 1000);

function toggleProfileDropdown() {
    const dropdown = document.getElementById('profileDropdown');
    if (!dropdown) return;

    dropdown.style.display =
        dropdown.style.display === 'block' ? 'none' : 'block';
}


// =====================
// GLOBAL VIEW SWITCHER
// =====================
window.switchView = function (viewId) {
    console.log("Switching view to:", viewId);

    const sections = document.querySelectorAll('.view-section');
    sections.forEach(section => {
        section.classList.remove('active');
    });

    const target = document.getElementById(viewId);
    if (target) {
        target.classList.add('active');
    } else {
        console.error("View not found:", viewId);
    }
};

// =====================
// BED AUTO SELECTION
// =====================
window.setBedSelection = function (bedId) {
    console.log("Setting bed:", bedId);

    const bedSelect = document.getElementById('bedSelect');
    if (!bedSelect) {
        console.error("bedSelect not found");
        return;
    }

    bedSelect.value = bedId;
    bedSelect.dispatchEvent(new Event('change'));
};

// =====================
// START INTAKE → REDIRECT
// =====================
window.startIntake = function (bedId) {
    closeModal('bedModal');

    // Redirect to Registration page with bedId
    window.location.href = `/Home/Registration?bedId=${bedId}`;
};